using AppointmentsApi.Application.Appointments;
using AppointmentsApi.Application.Common.Abstractions;

namespace AppointmentsApi.Application.Common.Commands.Appointments;

public sealed record BookAppointmentCommand(
    Guid DoctorId,
    Guid PatientId,
    Guid ServiceId,
    DateTime StartsAt) : ICommand<AppointmentResponse>;
