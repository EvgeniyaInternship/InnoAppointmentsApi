using AppointmentsApi.Application.Appointments;
using AppointmentsApi.Application.Common.Commands.Appointments;
using AppointmentsApi.Domain.Entities;
using AppointmentsApi.Domain.Enum;

namespace AppointmentsApi.Application.Common.Mappings;

public static class AppointmentMappingExtensions
{
    public static AppointmentResponse ToResponse(this AppointmentEntity entity)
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
            entity.UpdatedAt);
    }

    public static AppointmentEntity ToEntity(
        this BookAppointmentCommand command,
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
