using AppointmentsApi.Application.Scheduling.TimeSlots;
using AppointmentsApi.Domain.Entities;
using AppointmentsApi.Domain.Enum;
using AppointmentsApi.Domain.Exceptions;
using AppointmentsApi.Domain.Interfaces;

namespace AppointmentsApi.Application.Scheduling;

public sealed class ScheduleReader(
    IServiceCatalog serviceCatalog,
    IDoctorWorkingHoursRepository workingHours,
    IScheduleExceptionRepository scheduleExceptions,
    IAppointmentRepository appointments)
{
    public async Task<ServiceDetails> RequireServiceAsync(
        Guid serviceId,
        Guid doctorId,
        CancellationToken cancellationToken)
    {
        var service = await serviceCatalog.GetActiveServiceAsync(serviceId, cancellationToken);
        if (service is null)
            throw new NotFoundException($"Service {serviceId} was not found.");
        if (service.DoctorId != doctorId)
            throw new ConflictException("The service belongs to another doctor.");
        if (service.DurationMinutes <= 0)
            throw new ConflictException("The service duration must be greater than zero.");

        return service;
    }

    public async Task<IReadOnlyList<TimeSlotResponse>> GetAvailableSlotsAsync(
        Guid doctorId,
        Guid serviceId,
        DateOnly date,
        Guid? ignoreAppointmentId,
        CancellationToken cancellationToken)
    {
        var service = await RequireServiceAsync(serviceId, doctorId, cancellationToken);
        return await GetAvailableSlotsAsync(doctorId, date, service.DurationMinutes, ignoreAppointmentId, cancellationToken);
    }

    public async Task<IReadOnlyList<TimeSlotResponse>> GetAvailableSlotsAsync(
        Guid doctorId,
        DateOnly date,
        int durationMinutes,
        Guid? ignoreAppointmentId,
        CancellationToken cancellationToken)
    {
        var day = (int)date.DayOfWeek;
        var weekly = await workingHours.GetAllAsync(
            hours => hours.DoctorId == doctorId && (int)hours.DayOfWeek == day,
            0,
            0,
            cancellationToken);
        var exceptions = await scheduleExceptions.GetAllAsync(
            exception => exception.DoctorId == doctorId && exception.Date == date,
            0,
            0,
            cancellationToken);
        var busy = await LoadBusyAppointmentsAsync(doctorId, date, ignoreAppointmentId, cancellationToken);
        return TimeSlotCalculator.Calculate(date, durationMinutes, weekly, exceptions, busy);
    }

    public async Task EnsureNoOverlapAsync(
        Guid doctorId,
        DateTime startsAt,
        DateTime endsAt,
        Guid? ignoreAppointmentId,
        CancellationToken cancellationToken)
    {
        var scheduled = (int)AppointmentStatus.Scheduled;
        var completed = (int)AppointmentStatus.Completed;
        var ignoredId = ignoreAppointmentId ?? Guid.Empty;
        var overlaps = await appointments.CountAsync(
            appointment => appointment.DoctorId == doctorId
                && appointment.Id != ignoredId
                && appointment.StartsAt < endsAt
                && appointment.EndsAt > startsAt
                && ((int)appointment.Status == scheduled || (int)appointment.Status == completed),
            cancellationToken);
        if (overlaps > 0)
            throw new ConflictException("The requested time overlaps another appointment.");
    }

    private async Task<IReadOnlyList<AppointmentEntity>> LoadBusyAppointmentsAsync(
        Guid doctorId,
        DateOnly date,
        Guid? ignoreAppointmentId,
        CancellationToken cancellationToken)
    {
        var dayStart = date.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var dayEnd = dayStart.AddDays(1);
        var scheduled = (int)AppointmentStatus.Scheduled;
        var completed = (int)AppointmentStatus.Completed;
        var entities = await appointments.GetAllAsync(
            appointment => appointment.DoctorId == doctorId
                && appointment.StartsAt < dayEnd
                && appointment.EndsAt > dayStart
                && ((int)appointment.Status == scheduled || (int)appointment.Status == completed),
            0,
            0,
            cancellationToken);
        if (ignoreAppointmentId is not Guid ignoredId)
            return entities.ToList();

        return entities.Where(appointment => appointment.Id != ignoredId).ToList();
    }
}
