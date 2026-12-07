using AppointmentsApi.Application.Scheduling.Requests;
using AppointmentsApi.Application.Scheduling.WorkingHours;
using AppointmentsApi.Domain.Entities;

namespace AppointmentsApi.Application.Scheduling.Mappings;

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

    public static DoctorWorkingHoursEntity ToEntity(this DoctorScheduleWindow window, Guid id, Guid doctorId)
    {
        return new DoctorWorkingHoursEntity
        {
            Id = id,
            DoctorId = doctorId,
            DayOfWeek = window.DayOfWeek,
            StartTime = window.StartTime,
            EndTime = window.EndTime
        };
    }
}
