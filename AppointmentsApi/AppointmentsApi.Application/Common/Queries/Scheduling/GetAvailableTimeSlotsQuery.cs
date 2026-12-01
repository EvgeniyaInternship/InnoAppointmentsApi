using AppointmentsApi.Application.Common.Abstractions;
using AppointmentsApi.Application.Scheduling.TimeSlots;

namespace AppointmentsApi.Application.Common.Queries.Scheduling;

public sealed record GetAvailableTimeSlotsQuery(Guid DoctorId, Guid ServiceId, DateOnly Date)
    : IQuery<IReadOnlyList<TimeSlotResponse>>;
