namespace AppointmentsApi.Domain.Entities;

public sealed class AppointmentResultEntity
{
    public Guid Id { get; init; }
    public Guid AppointmentId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Recommendations { get; set; } = string.Empty;
}
