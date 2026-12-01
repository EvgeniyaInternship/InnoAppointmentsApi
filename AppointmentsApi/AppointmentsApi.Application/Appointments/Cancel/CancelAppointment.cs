using AppointmentsApi.Application.Common.Commands.Appointments;
using AppointmentsApi.Application.Common.Mappings;
using AppointmentsApi.Domain.Enum;
using AppointmentsApi.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace AppointmentsApi.Application.Appointments.Cancel;

public sealed class CancelAppointmentValidator : AbstractValidator<CancelAppointmentCommand>
{
    public CancelAppointmentValidator()
    {
        RuleFor(command => command.AppointmentId).NotEmpty();
    }
}

public sealed class CancelAppointmentHandler(IAppointmentRepository appointments)
    : IRequestHandler<CancelAppointmentCommand, AppointmentResponse>
{
    public async Task<AppointmentResponse> Handle(CancelAppointmentCommand request, CancellationToken cancellationToken)
    {
        var appointment = await appointments.GetAsync(item => item.Id == request.AppointmentId, cancellationToken)
            ?? throw new KeyNotFoundException($"Appointment {request.AppointmentId} was not found.");
        AppointmentRules.EnsureScheduled(appointment);
        appointment.Status = AppointmentStatus.Cancelled;
        appointment.UpdatedAt = DateTime.UtcNow;
        await appointments.UpdateAsync(appointment, cancellationToken);
        return appointment.ToResponse();
    }
}
