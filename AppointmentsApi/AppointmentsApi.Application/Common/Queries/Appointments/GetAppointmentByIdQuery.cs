using AppointmentsApi.Application.Appointments;
using AppointmentsApi.Application.Common.Abstractions;

namespace AppointmentsApi.Application.Common.Queries.Appointments;

public sealed record GetAppointmentByIdQuery(Guid AppointmentId) : IQuery<AppointmentResponse>;
