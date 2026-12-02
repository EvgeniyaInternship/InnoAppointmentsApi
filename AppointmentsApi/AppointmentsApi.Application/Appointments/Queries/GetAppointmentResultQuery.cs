using AppointmentsApi.Application.Common.Abstractions;

namespace AppointmentsApi.Application.Appointments.Queries;

public sealed record GetAppointmentResultQuery(Guid AppointmentId) : IQuery<AppointmentResultResponse>;
