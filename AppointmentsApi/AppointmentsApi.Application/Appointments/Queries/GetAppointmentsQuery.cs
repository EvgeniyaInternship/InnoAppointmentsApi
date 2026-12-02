using AppointmentsApi.Application.Common.Abstractions;
using AppointmentsApi.Application.Common.Models;
using AppointmentsApi.Domain.Enum;

namespace AppointmentsApi.Application.Appointments.Queries;

public sealed record GetAppointmentsQuery(
    Guid? DoctorId,
    Guid? PatientId,
    AppointmentStatus? Status,
    int PageNumber = 0,
    int PageSize = 10) : IQuery<PagedResult<AppointmentResponse>>;
