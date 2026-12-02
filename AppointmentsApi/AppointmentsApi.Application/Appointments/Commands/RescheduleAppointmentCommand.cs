using AppointmentsApi.Application.Common.Abstractions;

namespace AppointmentsApi.Application.Appointments.Commands;

public sealed record RescheduleAppointmentCommand(Guid AppointmentId, DateTime StartsAt) : ICommand<AppointmentResponse>;
