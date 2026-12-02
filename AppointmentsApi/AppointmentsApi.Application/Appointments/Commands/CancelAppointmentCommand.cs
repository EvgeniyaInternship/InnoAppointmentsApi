using AppointmentsApi.Application.Common.Abstractions;

namespace AppointmentsApi.Application.Appointments.Commands;

public sealed record CancelAppointmentCommand(Guid AppointmentId) : ICommand<AppointmentResponse>;
