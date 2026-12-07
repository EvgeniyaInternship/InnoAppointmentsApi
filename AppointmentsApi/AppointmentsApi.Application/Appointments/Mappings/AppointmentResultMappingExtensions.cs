using AppointmentsApi.Application.Appointments.Requests;
using AppointmentsApi.Domain.Entities;

namespace AppointmentsApi.Application.Appointments.Mappings;

public static class AppointmentResultMappingExtensions
{
    public static AppointmentResultResponse ToResponse(this AppointmentResultEntity entity)
    {
        return new AppointmentResultResponse(
            entity.Id,
            entity.AppointmentId,
            entity.Title,
            entity.Description,
            entity.Recommendations);
    }

    public static AppointmentResultEntity ToEntity(
        this UpdateAppointmentCommand command,
        Guid id,
        Guid appointmentId)
    {
        return new AppointmentResultEntity
        {
            Id = id,
            AppointmentId = appointmentId,
            Title = command.Title ?? string.Empty,
            Description = command.Description ?? string.Empty,
            Recommendations = command.Recommendations ?? string.Empty
        };
    }
}
