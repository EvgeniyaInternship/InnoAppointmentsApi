using AppointmentsApi.Application.Common.Commands.Appointments;
using AppointmentsApi.Application.Common.Mappings;
using AppointmentsApi.Domain.Enum;
using AppointmentsApi.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace AppointmentsApi.Application.Appointments.MarkNoShow;

public sealed class MarkNoShowValidator : AbstractValidator<MarkNoShowCommand>
{
    public MarkNoShowValidator()
    {
        RuleFor(command => command.AppointmentId).NotEmpty();
    }
}

public sealed class MarkNoShowHandler(IAppointmentRepository appointments)
    : IRequestHandler<MarkNoShowCommand, AppointmentResponse>
{
    public async Task<AppointmentResponse> Handle(MarkNoShowCommand request, CancellationToken cancellationToken)
    {
        var appointment = await appointments.GetAsync(item => item.Id == request.AppointmentId, cancellationToken)
            ?? throw new KeyNotFoundException($"Appointment {request.AppointmentId} was not found.");
        AppointmentRules.EnsureScheduled(appointment);
        appointment.Status = AppointmentStatus.NoShow;
        appointment.UpdatedAt = DateTime.UtcNow;
        await appointments.UpdateAsync(appointment, cancellationToken);
        return appointment.ToResponse();
    }
}
