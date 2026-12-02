using AppointmentsApi.Application.Common.Abstractions;

namespace AppointmentsApi.Application.Appointments.Commands;

public sealed record CompleteAppointmentCommand(
    Guid AppointmentId,
    string Title,
    string Description,
    string Recommendations) : ICommand<CompleteAppointmentResponse>;
