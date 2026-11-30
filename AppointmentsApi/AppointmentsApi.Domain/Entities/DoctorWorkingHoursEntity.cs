namespace AppointmentsApi.Domain.Entities;

public sealed class DoctorWorkingHoursEntity
{
    public Guid Id { get; init; }
    public Guid DoctorId { get; set; }
    public DayOfWeek DayOfWeek { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
}
