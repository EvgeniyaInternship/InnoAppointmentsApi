using AppointmentsApi.Application.Common.Commands.Appointments;
using AppointmentsApi.Application.Common.Mappings;
using AppointmentsApi.Domain.Enum;
using AppointmentsApi.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace AppointmentsApi.Application.Appointments.Complete;

public sealed record CompleteAppointmentResponse(AppointmentResponse Appointment, AppointmentResultResponse Result);

public sealed class CompleteAppointmentValidator : AbstractValidator<CompleteAppointmentCommand>
{
    public CompleteAppointmentValidator()
    {
        RuleFor(command => command.AppointmentId).NotEmpty();
        RuleFor(command => command.Title).NotEmpty();
        RuleFor(command => command.Description).NotEmpty();
        RuleFor(command => command.Recommendations).NotEmpty();
    }
}

public sealed class CompleteAppointmentHandler(
    IAppointmentRepository appointments,
    IAppointmentResultRepository results)
    : IRequestHandler<CompleteAppointmentCommand, CompleteAppointmentResponse>
{
    public async Task<CompleteAppointmentResponse> Handle(CompleteAppointmentCommand request, CancellationToken cancellationToken)
    {
        var appointment = await appointments.GetAsync(item => item.Id == request.AppointmentId, cancellationToken)
            ?? throw new KeyNotFoundException($"Appointment {request.AppointmentId} was not found.");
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
}
