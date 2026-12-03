using AppointmentsApi.Application.Appointments.Mappings;
using AppointmentsApi.Application.Appointments.Requests;
using AppointmentsApi.Application.Common;
using AppointmentsApi.Application.Common.Models;
using AppointmentsApi.Application.Scheduling;
using AppointmentsApi.Domain.Entities;
using AppointmentsApi.Domain.Enum;
using AppointmentsApi.Domain.Exceptions;
using AppointmentsApi.Domain.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;
using System.Linq.Expressions;

namespace AppointmentsApi.Application.Appointments;

public sealed class AppointmentCommandHandlers(
    ScheduleReader scheduleReader,
    IAppointmentRepository appointments,
    IAppointmentResultRepository results,
    ILogger<AppointmentCommandHandlers> logger)
    : IRequestHandler<BookAppointmentCommand, AppointmentResponse>,
        IRequestHandler<RescheduleAppointmentCommand, AppointmentResponse>,
        IRequestHandler<CancelAppointmentCommand, AppointmentResponse>,
        IRequestHandler<MarkNoShowCommand, AppointmentResponse>,
        IRequestHandler<CompleteAppointmentCommand, CompleteAppointmentResponse>
{
    public async Task<AppointmentResponse> Handle(BookAppointmentCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var startsAt = UtcTime.Normalize(request.StartsAt);
            var service = await scheduleReader.RequireServiceAsync(request.ServiceId, request.DoctorId, cancellationToken);
            var endsAt = startsAt.AddMinutes(service.DurationMinutes);
            var slots = await scheduleReader.GetAvailableSlotsAsync(
                request.DoctorId,
                DateOnly.FromDateTime(startsAt),
                service.DurationMinutes,
                ignoreAppointmentId: null,
                cancellationToken);
            if (!slots.Any(slot => slot.StartsAt == startsAt))
                throw new ConflictException("The requested time is not available.");

            await scheduleReader.EnsureNoOverlapAsync(request.DoctorId, startsAt, endsAt, ignoreAppointmentId: null, cancellationToken);
            var entity = request.ToEntity(Guid.NewGuid(), startsAt, endsAt, DateTime.UtcNow);
            await appointments.AddAsync(entity, cancellationToken);
            return entity.ToResponse();
        }
        catch (Exception exception) when (exception is not AppException)
        {
            logger.LogError(exception, "Booking an appointment failed.");
            throw new ServerException("An error occurred while booking the appointment.", exception);
        }
    }

    public async Task<AppointmentResponse> Handle(RescheduleAppointmentCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var appointment = await RequireAsync(request.AppointmentId, cancellationToken);
            AppointmentRules.EnsureScheduled(appointment);
            var startsAt = UtcTime.Normalize(request.StartsAt);
            var service = await scheduleReader.RequireServiceAsync(appointment.ServiceId, appointment.DoctorId, cancellationToken);
            var endsAt = startsAt.AddMinutes(service.DurationMinutes);
            var slots = await scheduleReader.GetAvailableSlotsAsync(
                appointment.DoctorId,
                DateOnly.FromDateTime(startsAt),
                service.DurationMinutes,
                appointment.Id,
                cancellationToken);
            if (!slots.Any(slot => slot.StartsAt == startsAt))
                throw new ConflictException("The requested time is not available.");

            await scheduleReader.EnsureNoOverlapAsync(appointment.DoctorId, startsAt, endsAt, appointment.Id, cancellationToken);
            appointment.StartsAt = startsAt;
            appointment.EndsAt = endsAt;
            appointment.UpdatedAt = DateTime.UtcNow;
            await appointments.UpdateAsync(appointment, cancellationToken);
            return appointment.ToResponse();
        }
        catch (Exception exception) when (exception is not AppException)
        {
            logger.LogError(exception, "Rescheduling appointment {AppointmentId} failed.", request.AppointmentId);
            throw new ServerException("An error occurred while rescheduling the appointment.", exception);
        }
    }

    public async Task<AppointmentResponse> Handle(CancelAppointmentCommand request, CancellationToken cancellationToken)
    {
        try
        {
            return await ChangeStatusAsync(request.AppointmentId, AppointmentStatus.Cancelled, cancellationToken);
        }
        catch (Exception exception) when (exception is not AppException)
        {
            logger.LogError(exception, "Cancelling appointment {AppointmentId} failed.", request.AppointmentId);
            throw new ServerException("An error occurred while cancelling the appointment.", exception);
        }
    }

    public async Task<AppointmentResponse> Handle(MarkNoShowCommand request, CancellationToken cancellationToken)
    {
        try
        {
            return await ChangeStatusAsync(request.AppointmentId, AppointmentStatus.NoShow, cancellationToken);
        }
        catch (Exception exception) when (exception is not AppException)
        {
            logger.LogError(exception, "Marking appointment {AppointmentId} as no-show failed.", request.AppointmentId);
            throw new ServerException("An error occurred while marking the appointment as no-show.", exception);
        }
    }

    public async Task<CompleteAppointmentResponse> Handle(CompleteAppointmentCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var appointment = await RequireAsync(request.AppointmentId, cancellationToken);
            AppointmentRules.EnsureScheduled(appointment);
            var existingResult = await results.GetAsync(result => result.AppointmentId == appointment.Id, cancellationToken);
            if (existingResult is not null)
                throw new ConflictException("This appointment already has a result.");

            appointment.Status = AppointmentStatus.Completed;
            appointment.UpdatedAt = DateTime.UtcNow;
            await appointments.UpdateAsync(appointment, cancellationToken);
            var result = request.ToEntity(Guid.NewGuid(), appointment.Id);
            await results.AddAsync(result, cancellationToken);
            return new CompleteAppointmentResponse(appointment.ToResponse(), result.ToResponse());
        }
        catch (Exception exception) when (exception is not AppException)
        {
            logger.LogError(exception, "Completing appointment {AppointmentId} failed.", request.AppointmentId);
            throw new ServerException("An error occurred while completing the appointment.", exception);
        }
    }

    private async Task<AppointmentResponse> ChangeStatusAsync(
        Guid appointmentId,
        AppointmentStatus status,
        CancellationToken cancellationToken)
    {
        var appointment = await RequireAsync(appointmentId, cancellationToken);
        AppointmentRules.EnsureScheduled(appointment);
        appointment.Status = status;
        appointment.UpdatedAt = DateTime.UtcNow;
        await appointments.UpdateAsync(appointment, cancellationToken);
        return appointment.ToResponse();
    }

    private async Task<AppointmentEntity> RequireAsync(Guid appointmentId, CancellationToken cancellationToken)
    {
        return await appointments.GetAsync(item => item.Id == appointmentId, cancellationToken)
            ?? throw new NotFoundException($"Appointment {appointmentId} was not found.");
    }
}

public sealed class AppointmentQueryHandlers(
    IAppointmentRepository appointments,
    IAppointmentResultRepository results,
    ILogger<AppointmentQueryHandlers> logger)
    : IRequestHandler<GetAppointmentByIdQuery, AppointmentResponse>,
        IRequestHandler<GetAppointmentsQuery, PagedResult<AppointmentResponse>>,
        IRequestHandler<GetAppointmentResultQuery, AppointmentResultResponse>
{
    public async Task<AppointmentResponse> Handle(GetAppointmentByIdQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var appointment = await RequireAsync(request.AppointmentId, cancellationToken);
            return appointment.ToResponse();
        }
        catch (Exception exception) when (exception is not AppException)
        {
            logger.LogError(exception, "Loading appointment {AppointmentId} failed.", request.AppointmentId);
            throw new ServerException("An error occurred while loading the appointment.", exception);
        }
    }

    public async Task<PagedResult<AppointmentResponse>> Handle(GetAppointmentsQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var predicate = BuildPredicate(request);
            var totalCount = await appointments.CountAsync(predicate, cancellationToken);
            var items = await appointments.GetAllAsync(predicate, request.PageNumber, request.PageSize, cancellationToken);
            return PagedResult<AppointmentResponse>.Create(
                request.PageNumber,
                request.PageSize,
                totalCount,
                items.Select(appointment => appointment.ToResponse()).ToList());
        }
        catch (Exception exception) when (exception is not AppException)
        {
            logger.LogError(exception, "Loading appointments failed.");
            throw new ServerException("An error occurred while loading appointments.", exception);
        }
    }

    public async Task<AppointmentResultResponse> Handle(GetAppointmentResultQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var result = await results.GetAsync(item => item.AppointmentId == request.AppointmentId, cancellationToken)
                ?? throw new NotFoundException($"Appointment {request.AppointmentId} has no result.");
            return result.ToResponse();
        }
        catch (Exception exception) when (exception is not AppException)
        {
            logger.LogError(exception, "Loading the result for appointment {AppointmentId} failed.", request.AppointmentId);
            throw new ServerException("An error occurred while loading the appointment result.", exception);
        }
    }

    private async Task<AppointmentEntity> RequireAsync(Guid appointmentId, CancellationToken cancellationToken)
    {
        return await appointments.GetAsync(item => item.Id == appointmentId, cancellationToken)
            ?? throw new NotFoundException($"Appointment {appointmentId} was not found.");
    }

    private static Expression<Func<AppointmentEntity, bool>> BuildPredicate(GetAppointmentsQuery request)
    {
        var status = request.Status is AppointmentStatus value ? (int?)value : null;
        var ownerDoctorId = request.OwnerDoctorId;
        var ownerPatientId = request.OwnerPatientId;
        var unrestricted = ownerDoctorId == null && ownerPatientId == null;
        return appointment =>
            (unrestricted
                || (ownerDoctorId != null && appointment.DoctorId == ownerDoctorId)
                || (ownerPatientId != null && appointment.PatientId == ownerPatientId))
            && (request.DoctorId == null || appointment.DoctorId == request.DoctorId)
            && (request.PatientId == null || appointment.PatientId == request.PatientId)
            && (status == null || (int)appointment.Status == status);
    }
}
