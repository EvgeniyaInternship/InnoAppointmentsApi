using AppointmentsApi.Application.Common.Abstractions;
using AppointmentsApi.Application.Common.Models;
using AppointmentsApi.Application.Scheduling.Exceptions;
using AppointmentsApi.Application.Scheduling.TimeSlots;
using AppointmentsApi.Application.Scheduling.WorkingHours;

namespace AppointmentsApi.Application.Scheduling.Requests;

public sealed record GetDoctorScheduleQuery(Guid? DoctorId) : IQuery<IReadOnlyList<WorkingHoursResponse>>;

public sealed record GetScheduleExceptionsQuery(Guid DoctorId, DateOnly? Date, int PageNumber = 0, int PageSize = 10)
    : IQuery<PagedResult<ScheduleExceptionResponse>>;

public sealed record GetScheduleExceptionQuery(Guid Id) : IQuery<ScheduleExceptionResponse>;

public sealed record GetAvailableTimeSlotsQuery(Guid DoctorId, Guid ServiceId, DateOnly Date)
    : IQuery<IReadOnlyList<TimeSlotResponse>>;
