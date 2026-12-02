namespace AppointmentsApi.Application.Scheduling.WorkingHours;

public sealed record WorkingHoursResponse(
    Guid Id,
    Guid DoctorId,
    DayOfWeek DayOfWeek,
    TimeOnly StartTime,
    TimeOnly EndTime);
