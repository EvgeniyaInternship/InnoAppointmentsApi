namespace AppointmentsApi.Application.Appointments;

public sealed record AppointmentResultResponse(
    Guid Id,
    Guid AppointmentId,
    string Title,
    string Description,
    string Recommendations);
