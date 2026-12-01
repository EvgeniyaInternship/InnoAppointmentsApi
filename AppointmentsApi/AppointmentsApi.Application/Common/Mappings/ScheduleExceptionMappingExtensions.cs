using AppointmentsApi.Application.Common.Commands.Scheduling;
using AppointmentsApi.Application.Scheduling.Exceptions;
using AppointmentsApi.Domain.Entities;

namespace AppointmentsApi.Application.Common.Mappings;

public static class ScheduleExceptionMappingExtensions
{
    public static ScheduleExceptionResponse ToResponse(this ScheduleExceptionEntity entity)
    {
        return new ScheduleExceptionResponse(
            entity.Id,
            entity.DoctorId,
            entity.Date,
            entity.Type,
            entity.StartTime,
            entity.EndTime);
    }

    public static ScheduleExceptionEntity ToEntity(this CreateScheduleExceptionCommand command, Guid id)
    {
        return new ScheduleExceptionEntity
        {
            Id = id,
            DoctorId = command.DoctorId,
            Date = command.Date,
            Type = command.Type,
            StartTime = command.StartTime,
            EndTime = command.EndTime
        };
    }

    public static ScheduleExceptionEntity ToEntity(this UpdateScheduleExceptionCommand command)
    {
        return new ScheduleExceptionEntity
        {
            Id = command.Id,
            DoctorId = command.DoctorId,
            Date = command.Date,
            Type = command.Type,
            StartTime = command.StartTime,
            EndTime = command.EndTime
        };
    }
}
