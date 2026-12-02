using AppointmentsApi.Domain.Enum;

namespace AppointmentsApi.Application.Scheduling.Exceptions;

public sealed record ScheduleExceptionResponse(
    Guid Id,
    Guid DoctorId,
    DateOnly Date,
    ScheduleExceptionType Type,
    TimeOnly? StartTime,
    TimeOnly? EndTime);
