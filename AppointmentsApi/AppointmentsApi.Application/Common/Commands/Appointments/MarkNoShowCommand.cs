using AppointmentsApi.Application.Appointments;
using AppointmentsApi.Application.Common.Abstractions;

namespace AppointmentsApi.Application.Common.Commands.Appointments;

public sealed record MarkNoShowCommand(Guid AppointmentId) : ICommand<AppointmentResponse>;
