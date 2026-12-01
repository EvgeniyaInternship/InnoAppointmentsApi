using AppointmentsApi.Application.Appointments;
using AppointmentsApi.Application.Common.Commands.Appointments;
using AppointmentsApi.Domain.Entities;

namespace AppointmentsApi.Application.Common.Mappings;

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

    public static AppointmentResultEntity ToEntity(this CompleteAppointmentCommand command, Guid id, Guid appointmentId)
    {
        return new AppointmentResultEntity
        {
            Id = id,
            AppointmentId = appointmentId,
            Title = command.Title,
            Description = command.Description,
            Recommendations = command.Recommendations
        };
    }
}
