using AppointmentsApi.Application.Common.Abstractions;
using AppointmentsApi.Domain.Enum;
using MediatR;

namespace AppointmentsApi.Application.Appointments.Requests;

public sealed record CreateAppointmentCommand(
    Guid DoctorId,
    Guid PatientId,
    Guid ServiceId,
    DateTime StartsAt) : ICommand<AppointmentResponse>;

public sealed record UpdateAppointmentCommand(
    Guid Id,
    DateTime? StartsAt,
    AppointmentStatus? Status,
    string? Title,
    string? Description,
    string? Recommendations) : ICommand<AppointmentUpdateResponse>;

public sealed record DeleteAppointmentCommand(Guid Id) : ICommand<Unit>;
