using AppointmentsApi.Application.Appointments;
using AppointmentsApi.Application.Common.Abstractions;
using AppointmentsApi.Application.Common.Models;
using AppointmentsApi.Domain.Enum;

namespace AppointmentsApi.Application.Common.Queries.Appointments;

public sealed record GetAppointmentsQuery(
    Guid? DoctorId,
    Guid? PatientId,
    AppointmentStatus? Status,
    int PageNumber = 0,
    int PageSize = 10) : IQuery<PagedResult<AppointmentResponse>>;
