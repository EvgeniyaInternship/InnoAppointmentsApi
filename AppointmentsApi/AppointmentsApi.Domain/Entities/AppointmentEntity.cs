using AppointmentsApi.Domain.Enum;

namespace AppointmentsApi.Domain.Entities;

public sealed class AppointmentEntity
{
    public Guid Id { get; init; }
    public Guid DoctorId { get; set; }
    public Guid PatientId { get; set; }
    public Guid ServiceId { get; set; }
    public DateTime StartsAt { get; set; }
    public DateTime EndsAt { get; set; }
    public AppointmentStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
