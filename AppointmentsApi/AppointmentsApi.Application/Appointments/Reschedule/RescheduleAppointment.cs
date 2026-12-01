using AppointmentsApi.Application.Common;
using AppointmentsApi.Application.Common.Commands.Appointments;
using AppointmentsApi.Application.Common.Mappings;
using AppointmentsApi.Application.Scheduling;
using AppointmentsApi.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace AppointmentsApi.Application.Appointments.Reschedule;

public sealed class RescheduleAppointmentValidator : AbstractValidator<RescheduleAppointmentCommand>
{
    public RescheduleAppointmentValidator()
    {
        RuleFor(command => command.AppointmentId).NotEmpty();
        RuleFor(command => command.StartsAt).Must(startsAt => startsAt != default);
    }
}

public sealed class RescheduleAppointmentHandler(ScheduleReader scheduleReader, IAppointmentRepository appointments)
    : IRequestHandler<RescheduleAppointmentCommand, AppointmentResponse>
{
    public async Task<AppointmentResponse> Handle(RescheduleAppointmentCommand request, CancellationToken cancellationToken)
    {
        var appointment = await appointments.GetAsync(item => item.Id == request.AppointmentId, cancellationToken)
            ?? throw new KeyNotFoundException($"Appointment {request.AppointmentId} was not found.");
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
}
