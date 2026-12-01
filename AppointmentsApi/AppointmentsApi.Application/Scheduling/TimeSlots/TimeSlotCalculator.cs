using AppointmentsApi.Domain.Entities;
using AppointmentsApi.Domain.Enum;

namespace AppointmentsApi.Application.Scheduling.TimeSlots;

public static class TimeSlotCalculator
{
    public static IReadOnlyList<TimeSlotResponse> Calculate(
        DateOnly date,
        int durationMinutes,
        IEnumerable<DoctorWorkingHoursEntity> weeklyWindows,
        IEnumerable<ScheduleExceptionEntity> exceptions,
        IEnumerable<AppointmentEntity> busy)
    {
        if (durationMinutes <= 0 || exceptions.Any(exception => exception.Type == ScheduleExceptionType.DayOff))
            return [];

        var windows = weeklyWindows
            .Where(window => window.EndTime > window.StartTime)
            .Select(window => ToInterval(date, window.StartTime, window.EndTime))
            .ToList();

        foreach (var extra in exceptions.Where(IsExtraHours))
            windows.Add(ToInterval(date, extra.StartTime!.Value, extra.EndTime!.Value));

        windows = Merge(windows);

        foreach (var blocked in exceptions.Where(IsBlocked))
            windows = Subtract(windows, ToInterval(date, blocked.StartTime!.Value, blocked.EndTime!.Value));

        foreach (var appointment in busy)
            windows = Subtract(windows, (appointment.StartsAt, appointment.EndsAt));

        return Emit(windows, TimeSpan.FromMinutes(durationMinutes));
    }

    private static bool IsExtraHours(ScheduleExceptionEntity exception)
    {
        return exception.Type == ScheduleExceptionType.ExtraHours
            && exception.StartTime is not null
            && exception.EndTime is not null
            && exception.EndTime > exception.StartTime;
    }

    private static bool IsBlocked(ScheduleExceptionEntity exception)
    {
        return exception.Type == ScheduleExceptionType.Blocked
            && exception.StartTime is not null
            && exception.EndTime is not null
            && exception.EndTime > exception.StartTime;
    }

    private static (DateTime Start, DateTime End) ToInterval(DateOnly date, TimeOnly start, TimeOnly end)
    {
        return (
            date.ToDateTime(start, DateTimeKind.Utc),
            date.ToDateTime(end, DateTimeKind.Utc));
    }

    private static List<(DateTime Start, DateTime End)> Merge(List<(DateTime Start, DateTime End)> windows)
    {
        var ordered = windows.Where(window => window.End > window.Start).OrderBy(window => window.Start).ToList();
        if (ordered.Count == 0)
            return ordered;

        var merged = new List<(DateTime Start, DateTime End)> { ordered[0] };
        for (var index = 1; index < ordered.Count; index++)
        {
            var current = ordered[index];
            var last = merged[^1];
            if (current.Start <= last.End)
                merged[^1] = (last.Start, current.End > last.End ? current.End : last.End);
            else
                merged.Add(current);
        }

        return merged;
    }

    private static List<(DateTime Start, DateTime End)> Subtract(
        List<(DateTime Start, DateTime End)> windows,
        (DateTime Start, DateTime End) block)
    {
        var remaining = new List<(DateTime Start, DateTime End)>();
        foreach (var window in windows)
        {
            if (block.End <= window.Start || block.Start >= window.End)
            {
                remaining.Add(window);
                continue;
            }

            if (block.Start > window.Start)
                remaining.Add((window.Start, block.Start));
            if (block.End < window.End)
                remaining.Add((block.End, window.End));
        }

        return remaining;
    }

    private static IReadOnlyList<TimeSlotResponse> Emit(
        IEnumerable<(DateTime Start, DateTime End)> windows,
        TimeSpan duration)
    {
        var slots = new List<TimeSlotResponse>();
        foreach (var window in windows.OrderBy(window => window.Start))
        {
            var cursor = window.Start;
            while (cursor + duration <= window.End)
            {
                slots.Add(new TimeSlotResponse(cursor, cursor + duration));
                cursor += duration;
            }
        }

        return slots;
    }
}
