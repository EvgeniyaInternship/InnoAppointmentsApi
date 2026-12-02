using AppointmentsApi.Application.Appointments.Commands;
using AppointmentsApi.Application.Appointments.Queries;
using AppointmentsApi.Application.Common;
using AppointmentsApi.Application.Common.Mappings;
using AppointmentsApi.Application.Common.Models;
using AppointmentsApi.Application.Scheduling;
using AppointmentsApi.Domain.Entities;
using AppointmentsApi.Domain.Enum;
using AppointmentsApi.Domain.Interfaces;
using MediatR;
using System.Linq.Expressions;

namespace AppointmentsApi.Application.Appointments;

public sealed class AppointmentCommandHandlers(
    ScheduleReader scheduleReader,
    IAppointmentRepository appointments,
    IAppointmentResultRepository results)
    : IRequestHandler<BookAppointmentCommand, AppointmentResponse>,
        IRequestHandler<RescheduleAppointmentCommand, AppointmentResponse>,
        IRequestHandler<CancelAppointmentCommand, AppointmentResponse>,
        IRequestHandler<MarkNoShowCommand, AppointmentResponse>,
        IRequestHandler<CompleteAppointmentCommand, CompleteAppointmentResponse>
{
    public async Task<AppointmentResponse> Handle(BookAppointmentCommand request, CancellationToken cancellationToken)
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
            throw new InvalidOperationException("The requested time is not available.");

        await scheduleReader.EnsureNoOverlapAsync(request.DoctorId, startsAt, endsAt, ignoreAppointmentId: null, cancellationToken);
        var entity = request.ToEntity(Guid.NewGuid(), startsAt, endsAt, DateTime.UtcNow);
        await appointments.AddAsync(entity, cancellationToken);
        return entity.ToResponse();
    }

    public async Task<AppointmentResponse> Handle(RescheduleAppointmentCommand request, CancellationToken cancellationToken)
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
            throw new InvalidOperationException("The requested time is not available.");

        await scheduleReader.EnsureNoOverlapAsync(appointment.DoctorId, startsAt, endsAt, appointment.Id, cancellationToken);
        appointment.StartsAt = startsAt;
        appointment.EndsAt = endsAt;
        appointment.UpdatedAt = DateTime.UtcNow;
        await appointments.UpdateAsync(appointment, cancellationToken);
        return appointment.ToResponse();
    }

    public Task<AppointmentResponse> Handle(CancelAppointmentCommand request, CancellationToken cancellationToken)
    {
        return ChangeStatusAsync(request.AppointmentId, AppointmentStatus.Cancelled, cancellationToken);
    }

    public Task<AppointmentResponse> Handle(MarkNoShowCommand request, CancellationToken cancellationToken)
    {
        return ChangeStatusAsync(request.AppointmentId, AppointmentStatus.NoShow, cancellationToken);
    }

    public async Task<CompleteAppointmentResponse> Handle(CompleteAppointmentCommand request, CancellationToken cancellationToken)
    {
        var appointment = await RequireAsync(request.AppointmentId, cancellationToken);
        AppointmentRules.EnsureScheduled(appointment);
        var existingResult = await results.GetAsync(result => result.AppointmentId == appointment.Id, cancellationToken);
        if (existingResult is not null)
            throw new InvalidOperationException("This appointment already has a result.");

        appointment.Status = AppointmentStatus.Completed;
        appointment.UpdatedAt = DateTime.UtcNow;
        await appointments.UpdateAsync(appointment, cancellationToken);
        var result = request.ToEntity(Guid.NewGuid(), appointment.Id);
        await results.AddAsync(result, cancellationToken);
        return new CompleteAppointmentResponse(appointment.ToResponse(), result.ToResponse());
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
            ?? throw new KeyNotFoundException($"Appointment {appointmentId} was not found.");
    }
}

public sealed class AppointmentQueryHandlers(
    IAppointmentRepository appointments,
    IAppointmentResultRepository results)
    : IRequestHandler<GetAppointmentByIdQuery, AppointmentResponse>,
        IRequestHandler<GetAppointmentsQuery, PagedResult<AppointmentResponse>>,
        IRequestHandler<GetAppointmentResultQuery, AppointmentResultResponse>
{
    public async Task<AppointmentResponse> Handle(GetAppointmentByIdQuery request, CancellationToken cancellationToken)
    {
        var appointment = await RequireAsync(request.AppointmentId, cancellationToken);
        return appointment.ToResponse();
    }

    public async Task<PagedResult<AppointmentResponse>> Handle(GetAppointmentsQuery request, CancellationToken cancellationToken)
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

    public async Task<AppointmentResultResponse> Handle(GetAppointmentResultQuery request, CancellationToken cancellationToken)
    {
        var result = await results.GetAsync(item => item.AppointmentId == request.AppointmentId, cancellationToken)
            ?? throw new KeyNotFoundException($"Appointment {request.AppointmentId} has no result.");
        return result.ToResponse();
    }

    private async Task<AppointmentEntity> RequireAsync(Guid appointmentId, CancellationToken cancellationToken)
    {
        return await appointments.GetAsync(item => item.Id == appointmentId, cancellationToken)
            ?? throw new KeyNotFoundException($"Appointment {appointmentId} was not found.");
    }

    private static Expression<Func<AppointmentEntity, bool>> BuildPredicate(GetAppointmentsQuery request)
    {
        var status = request.Status is AppointmentStatus value ? (int?)value : null;
        return appointment =>
            (request.DoctorId == null || appointment.DoctorId == request.DoctorId)
            && (request.PatientId == null || appointment.PatientId == request.PatientId)
            && (status == null || (int)appointment.Status == status);
    }
}
