using AppointmentsApi.Application.Appointments.Requests;
using AppointmentsApi.Domain.Entities;
using AppointmentsApi.Domain.Enum;

namespace AppointmentsApi.Application.Appointments.Mappings;

public static class AppointmentMappingExtensions
{
    public static AppointmentResponse ToResponse(this AppointmentEntity entity, bool hasResult)
    {
        return new AppointmentResponse(
            entity.Id,
            entity.DoctorId,
            entity.PatientId,
            entity.ServiceId,
            entity.StartsAt,
            entity.EndsAt,
            entity.Status,
            entity.CreatedAt,
            entity.UpdatedAt,
            hasResult);
    }

    public static AppointmentEntity ToEntity(
        this CreateAppointmentCommand command,
        Guid id,
        DateTime startsAt,
        DateTime endsAt,
        DateTime timestamp)
    {
        return new AppointmentEntity
        {
            Id = id,
            DoctorId = command.DoctorId,
            PatientId = command.PatientId,
            ServiceId = command.ServiceId,
            StartsAt = startsAt,
            EndsAt = endsAt,
            Status = AppointmentStatus.Scheduled,
            CreatedAt = timestamp,
            UpdatedAt = timestamp
        };
    }
}
