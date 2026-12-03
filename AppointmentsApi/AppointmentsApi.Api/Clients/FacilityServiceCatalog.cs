using AppointmentsApi.Application.Scheduling;
using System.Net;
using System.Net.Http.Json;

namespace AppointmentsApi.Api.Clients;

public sealed class FacilityServiceCatalog(HttpClient httpClient) : IServiceCatalog
{
    public async Task<ServiceDetails?> GetActiveServiceAsync(Guid serviceId, CancellationToken cancellationToken)
    {
        using var response = await httpClient.GetAsync($"Service/{serviceId}", cancellationToken);
        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        if (!response.IsSuccessStatusCode)
            throw new HttpRequestException($"Facility service request failed with status {(int)response.StatusCode}.");

        var service = await response.Content.ReadFromJsonAsync<FacilityServiceResponse>(cancellationToken);
        if (service is null || !service.IsActive)
            return null;

        return new ServiceDetails(service.Id, service.DoctorId, service.DurationMinutes);
    }

    private sealed record FacilityServiceResponse(Guid Id, int DurationMinutes, bool IsActive, Guid DoctorId);
}
