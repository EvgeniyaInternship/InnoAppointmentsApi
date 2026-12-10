using AppointmentsApi.Domain.Enum;

namespace AppointmentsApi.Application.Appointments;

public sealed record AppointmentResponse(
    Guid Id,
    Guid DoctorId,
    Guid PatientId,
    Guid ServiceId,
    DateTime StartsAt,
    DateTime EndsAt,
    AppointmentStatus Status,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    bool HasResult);

public sealed record AppointmentUpdateResponse(
    AppointmentResponse Appointment,
    AppointmentResultResponse? Result);
