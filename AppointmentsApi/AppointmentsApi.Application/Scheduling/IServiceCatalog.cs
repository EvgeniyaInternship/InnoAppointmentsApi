namespace AppointmentsApi.Application.Scheduling;

public sealed record ServiceDetails(Guid ServiceId, Guid DoctorId, int DurationMinutes);

public interface IServiceCatalog
{
    Task<ServiceDetails?> GetActiveServiceAsync(Guid serviceId, CancellationToken cancellationToken);
}
