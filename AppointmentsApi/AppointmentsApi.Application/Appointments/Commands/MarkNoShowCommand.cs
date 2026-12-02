using AppointmentsApi.Application.Common.Abstractions;

namespace AppointmentsApi.Application.Appointments.Commands;

public sealed record MarkNoShowCommand(Guid AppointmentId) : ICommand<AppointmentResponse>;
