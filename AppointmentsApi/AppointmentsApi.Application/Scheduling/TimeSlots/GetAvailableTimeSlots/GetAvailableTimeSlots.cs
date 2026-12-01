using AppointmentsApi.Application.Common.Queries.Scheduling;
using FluentValidation;
using MediatR;

namespace AppointmentsApi.Application.Scheduling.TimeSlots.GetAvailableTimeSlots;

public sealed class GetAvailableTimeSlotsValidator : AbstractValidator<GetAvailableTimeSlotsQuery>
{
    public GetAvailableTimeSlotsValidator()
    {
        RuleFor(query => query.DoctorId).NotEmpty();
        RuleFor(query => query.ServiceId).NotEmpty();
    }
}

public sealed class GetAvailableTimeSlotsHandler(ScheduleReader scheduleReader)
    : IRequestHandler<GetAvailableTimeSlotsQuery, IReadOnlyList<TimeSlotResponse>>
{
    public Task<IReadOnlyList<TimeSlotResponse>> Handle(GetAvailableTimeSlotsQuery request, CancellationToken cancellationToken)
    {
        return scheduleReader.GetAvailableSlotsAsync(
            request.DoctorId,
            request.ServiceId,
            request.Date,
            ignoreAppointmentId: null,
            cancellationToken);
    }
}
