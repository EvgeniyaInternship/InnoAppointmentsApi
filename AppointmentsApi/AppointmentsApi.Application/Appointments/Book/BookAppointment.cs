using AppointmentsApi.Application.Common;
using AppointmentsApi.Application.Common.Commands.Appointments;
using AppointmentsApi.Application.Common.Mappings;
using AppointmentsApi.Application.Scheduling;
using AppointmentsApi.Domain.Interfaces;
using FluentValidation;
using MediatR;

namespace AppointmentsApi.Application.Appointments.Book;

public sealed class BookAppointmentValidator : AbstractValidator<BookAppointmentCommand>
{
    public BookAppointmentValidator()
    {
        RuleFor(command => command.DoctorId).NotEmpty();
        RuleFor(command => command.PatientId).NotEmpty();
        RuleFor(command => command.ServiceId).NotEmpty();
        RuleFor(command => command.StartsAt).Must(startsAt => startsAt != default);
    }
}

public sealed class BookAppointmentHandler(ScheduleReader scheduleReader, IAppointmentRepository appointments)
    : IRequestHandler<BookAppointmentCommand, AppointmentResponse>
{
    public async Task<AppointmentResponse> Handle(BookAppointmentCommand request, CancellationToken cancellationToken)
    {
        var startsAt = UtcTime.Normalize(request.StartsAt);
        var service = await scheduleReader.RequireServiceAsync(request.ServiceId, request.DoctorId, cancellationToken);
        var endsAt = startsAt.AddMinutes(service.DurationMinutes);
        var slots = await scheduleReader.GetAvailableSlotsAsync(
            request.DoctorId,
            DateOnly.FromDateTime(startsAt),
            service.DurationMinutes,
            ignoreAppointmentId: null,
            cancellationToken);
        if (!slots.Any(slot => slot.StartsAt == startsAt))
            throw new InvalidOperationException("The requested time is not available.");

        await scheduleReader.EnsureNoOverlapAsync(request.DoctorId, startsAt, endsAt, ignoreAppointmentId: null, cancellationToken);
        var entity = request.ToEntity(Guid.NewGuid(), startsAt, endsAt, DateTime.UtcNow);
        await appointments.AddAsync(entity, cancellationToken);
        return entity.ToResponse();
    }
}
