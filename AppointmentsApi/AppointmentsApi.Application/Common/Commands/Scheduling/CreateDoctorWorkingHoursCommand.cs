using AppointmentsApi.Application.Common.Abstractions;
using AppointmentsApi.Application.Scheduling.WorkingHours;

namespace AppointmentsApi.Application.Common.Commands.Scheduling;

public sealed record CreateDoctorWorkingHoursCommand(
    Guid DoctorId,
    DayOfWeek DayOfWeek,
    TimeOnly StartTime,
    TimeOnly EndTime) : ICommand<WorkingHoursResponse>;
