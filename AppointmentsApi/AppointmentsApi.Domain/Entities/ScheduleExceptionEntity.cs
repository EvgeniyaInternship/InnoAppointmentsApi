using AppointmentsApi.Domain.Enum;

namespace AppointmentsApi.Domain.Entities;

public sealed class ScheduleExceptionEntity
{
    public Guid Id { get; init; }
    public Guid DoctorId { get; set; }
    public DateOnly Date { get; set; }
    public ScheduleExceptionType Type { get; set; }
    public TimeOnly? StartTime { get; set; }
    public TimeOnly? EndTime { get; set; }
}
