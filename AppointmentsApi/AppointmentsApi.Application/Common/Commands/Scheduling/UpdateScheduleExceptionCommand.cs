using AppointmentsApi.Application.Common.Abstractions;
using AppointmentsApi.Application.Scheduling.Exceptions;
using AppointmentsApi.Domain.Enum;

namespace AppointmentsApi.Application.Common.Commands.Scheduling;

public sealed record UpdateScheduleExceptionCommand(
    Guid Id,
    Guid DoctorId,
    DateOnly Date,
    ScheduleExceptionType Type,
    TimeOnly? StartTime,
    TimeOnly? EndTime) : ICommand<ScheduleExceptionResponse>;
