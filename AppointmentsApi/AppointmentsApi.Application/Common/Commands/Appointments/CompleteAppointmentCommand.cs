using AppointmentsApi.Application.Appointments.Complete;
using AppointmentsApi.Application.Common.Abstractions;

namespace AppointmentsApi.Application.Common.Commands.Appointments;

public sealed record CompleteAppointmentCommand(
    Guid AppointmentId,
    string Title,
    string Description,
    string Recommendations) : ICommand<CompleteAppointmentResponse>;
