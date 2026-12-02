using AppointmentsApi.Domain.Enum;

namespace AppointmentsApi.Application.Scheduling.Exceptions;

internal static class ScheduleExceptionRules
{
    public static bool HasValidInterval(ScheduleExceptionType type, TimeOnly? startTime, TimeOnly? endTime)
    {
        if (type == ScheduleExceptionType.DayOff)
            return startTime is null && endTime is null;

        return startTime is TimeOnly start && endTime is TimeOnly end && start < end;
    }
}
