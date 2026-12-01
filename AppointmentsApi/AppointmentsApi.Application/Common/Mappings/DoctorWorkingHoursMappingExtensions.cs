using AppointmentsApi.Application.Common.Commands.Scheduling;
using AppointmentsApi.Application.Scheduling.WorkingHours;
using AppointmentsApi.Domain.Entities;

namespace AppointmentsApi.Application.Common.Mappings;

public static class DoctorWorkingHoursMappingExtensions
{
    public static WorkingHoursResponse ToResponse(this DoctorWorkingHoursEntity entity)
    {
        return new WorkingHoursResponse(
            entity.Id,
            entity.DoctorId,
            entity.DayOfWeek,
            entity.StartTime,
            entity.EndTime);
    }

    public static DoctorWorkingHoursEntity ToEntity(this CreateDoctorWorkingHoursCommand command, Guid id)
    {
        return new DoctorWorkingHoursEntity
        {
            Id = id,
            DoctorId = command.DoctorId,
            DayOfWeek = command.DayOfWeek,
            StartTime = command.StartTime,
            EndTime = command.EndTime
        };
    }

    public static DoctorWorkingHoursEntity ToEntity(this UpdateDoctorWorkingHoursCommand command)
    {
        return new DoctorWorkingHoursEntity
        {
            Id = command.Id,
            DoctorId = command.DoctorId,
            DayOfWeek = command.DayOfWeek,
            StartTime = command.StartTime,
            EndTime = command.EndTime
        };
    }
}
