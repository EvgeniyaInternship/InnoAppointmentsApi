using AppointmentsApi.Application.Common.Abstractions;
using AppointmentsApi.Application.Common.Models;
using AppointmentsApi.Application.Scheduling.Exceptions;

namespace AppointmentsApi.Application.Common.Queries.Scheduling;

public sealed record GetScheduleExceptionsQuery(Guid DoctorId, DateOnly? Date, int PageNumber = 0, int PageSize = 10)
    : IQuery<PagedResult<ScheduleExceptionResponse>>;
