using AppointmentsApi.Application.Common.Abstractions;
using AppointmentsApi.Application.Common.Models;
using AppointmentsApi.Application.Scheduling.WorkingHours;

namespace AppointmentsApi.Application.Common.Queries.Scheduling;

public sealed record GetDoctorWorkingHoursQuery(Guid DoctorId, int PageNumber = 0, int PageSize = 10)
    : IQuery<PagedResult<WorkingHoursResponse>>;
