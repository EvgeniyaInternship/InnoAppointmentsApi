using AppointmentsApi.Application.Common.Abstractions;

namespace AppointmentsApi.Application.Appointments.Commands;

public sealed record BookAppointmentCommand(
    Guid DoctorId,
    Guid PatientId,
    Guid ServiceId,
    DateTime StartsAt) : ICommand<AppointmentResponse>;
