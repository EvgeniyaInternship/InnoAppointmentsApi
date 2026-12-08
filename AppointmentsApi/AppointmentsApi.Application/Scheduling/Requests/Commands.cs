using AppointmentsApi.Application.Common.Abstractions;
using AppointmentsApi.Application.Scheduling.Exceptions;
using AppointmentsApi.Application.Scheduling.WorkingHours;
using AppointmentsApi.Domain.Enum;
using MediatR;

namespace AppointmentsApi.Application.Scheduling.Requests;

public sealed record DoctorScheduleWindow(DayOfWeek DayOfWeek, TimeOnly StartTime, TimeOnly EndTime);

public sealed record UpdateDoctorScheduleCommand(
    Guid DoctorId,
    IReadOnlyList<DoctorScheduleWindow> Windows) : ICommand<IReadOnlyList<WorkingHoursResponse>>;

public sealed record DeleteDoctorScheduleCommand(Guid DoctorId) : ICommand<Unit>;

public sealed record CreateScheduleExceptionCommand(
    Guid DoctorId,
    DateOnly Date,
    ScheduleExceptionType Type,
    TimeOnly? StartTime,
    TimeOnly? EndTime) : ICommand<ScheduleExceptionResponse>;

public sealed record UpdateScheduleExceptionCommand(
    Guid Id,
    Guid DoctorId,
    DateOnly Date,
    ScheduleExceptionType Type,
    TimeOnly? StartTime,
    TimeOnly? EndTime) : ICommand<ScheduleExceptionResponse>;

public sealed record DeleteScheduleExceptionCommand(Guid Id) : ICommand<Unit>;
