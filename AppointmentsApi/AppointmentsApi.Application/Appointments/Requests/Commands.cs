using AppointmentsApi.Application.Common.Abstractions;

namespace AppointmentsApi.Application.Appointments.Requests;

public sealed record BookAppointmentCommand(
    Guid DoctorId,
    Guid PatientId,
    Guid ServiceId,
    DateTime StartsAt) : ICommand<AppointmentResponse>;

public sealed record RescheduleAppointmentCommand(Guid AppointmentId, DateTime StartsAt) : ICommand<AppointmentResponse>;

public sealed record CancelAppointmentCommand(Guid AppointmentId) : ICommand<AppointmentResponse>;

public sealed record MarkNoShowCommand(Guid AppointmentId) : ICommand<AppointmentResponse>;

public sealed record CompleteAppointmentCommand(
    Guid AppointmentId,
    string Title,
    string Description,
    string Recommendations) : ICommand<CompleteAppointmentResponse>;
