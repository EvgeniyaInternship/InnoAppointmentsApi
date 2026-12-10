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
    : IRequestHandler<CreateAppointmentCommand, AppointmentResponse>,
        IRequestHandler<UpdateAppointmentCommand, AppointmentUpdateResponse>,
        IRequestHandler<DeleteAppointmentCommand, Unit>
{
    public async Task<AppointmentResponse> Handle(CreateAppointmentCommand request, CancellationToken cancellationToken)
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
            return entity.ToResponse(hasResult: false);
        }
        catch (Exception exception) when (exception is not AppException)
        {
            logger.LogError(exception, "Creating an appointment failed.");
            throw new ServerException("An error occurred while creating the appointment.", exception);
        }
    }

    public async Task<AppointmentUpdateResponse> Handle(UpdateAppointmentCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var appointment = await RequireAsync(request.Id, cancellationToken);
            var writesResult = HasResult(request);
            var changesStatus = request.Status is AppointmentStatus status && status != appointment.Status;
            if (request.StartsAt is not null || changesStatus)
                AppointmentRules.EnsureScheduled(appointment);

            if (request.StartsAt is DateTime startsAt)
                await MoveAsync(appointment, startsAt, cancellationToken);

            if (request.Status is AppointmentStatus nextStatus)
            {
                appointment.Status = nextStatus;
                appointment.UpdatedAt = DateTime.UtcNow;
            }
            else if (writesResult && appointment.Status == AppointmentStatus.Scheduled)
            {
                appointment.Status = AppointmentStatus.Completed;
                appointment.UpdatedAt = DateTime.UtcNow;
            }

            await appointments.UpdateAsync(appointment, cancellationToken);
            var result = writesResult
                ? await SaveResultAsync(appointment.Id, request, cancellationToken)
                : await results.GetAsync(item => item.AppointmentId == appointment.Id, cancellationToken);
            return new AppointmentUpdateResponse(appointment.ToResponse(result is not null), result?.ToResponse());
        }
        catch (Exception exception) when (exception is not AppException)
        {
            logger.LogError(exception, "Updating appointment {AppointmentId} failed.", request.Id);
            throw new ServerException("An error occurred while updating the appointment.", exception);
        }
    }

    public async Task<Unit> Handle(DeleteAppointmentCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var appointment = await RequireAsync(request.Id, cancellationToken);
            var result = await results.GetAsync(item => item.AppointmentId == appointment.Id, cancellationToken);
            if (result is not null)
                await results.RemoveAsync(result, cancellationToken);

            await appointments.RemoveAsync(appointment, cancellationToken);
            return Unit.Value;
        }
        catch (Exception exception) when (exception is not AppException)
        {
            logger.LogError(exception, "Deleting appointment {AppointmentId} failed.", request.Id);
            throw new ServerException("An error occurred while deleting the appointment.", exception);
        }
    }

    private async Task MoveAsync(AppointmentEntity appointment, DateTime requestedStart, CancellationToken cancellationToken)
    {
        var startsAt = UtcTime.Normalize(requestedStart);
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
    }

    private async Task<AppointmentResultEntity> SaveResultAsync(
        Guid appointmentId,
        UpdateAppointmentCommand request,
        CancellationToken cancellationToken)
    {
        var existing = await results.GetAsync(item => item.AppointmentId == appointmentId, cancellationToken);
        if (existing is null)
        {
            var created = request.ToEntity(Guid.NewGuid(), appointmentId);
            await results.AddAsync(created, cancellationToken);
            return created;
        }

        existing.Title = request.Title ?? string.Empty;
        existing.Description = request.Description ?? string.Empty;
        existing.Recommendations = request.Recommendations ?? string.Empty;
        await results.UpdateAsync(existing, cancellationToken);
        return existing;
    }

    private static bool HasResult(UpdateAppointmentCommand request)
    {
        return request.Title is not null || request.Description is not null || request.Recommendations is not null;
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
            var result = await results.GetAsync(item => item.AppointmentId == appointment.Id, cancellationToken);
            return appointment.ToResponse(result is not null);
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
            var items = (await appointments.GetAllAsync(predicate, request.PageNumber, request.PageSize, cancellationToken)).ToList();
            var resultIds = await results.ListAppointmentIdsAsync(items.Select(item => item.Id).ToArray(), cancellationToken);
            return PagedResult<AppointmentResponse>.Create(
                request.PageNumber,
                request.PageSize,
                totalCount,
                items.Select(appointment => appointment.ToResponse(resultIds.Contains(appointment.Id))).ToList());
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
