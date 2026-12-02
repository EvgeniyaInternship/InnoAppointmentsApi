using AppointmentsApi.Application.Common.Abstractions;
using AppointmentsApi.Application.Scheduling.TimeSlots;

namespace AppointmentsApi.Application.Scheduling.Queries;

public sealed record GetAvailableTimeSlotsQuery(Guid DoctorId, Guid ServiceId, DateOnly Date)
    : IQuery<IReadOnlyList<TimeSlotResponse>>;
