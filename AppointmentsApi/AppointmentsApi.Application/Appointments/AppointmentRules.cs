using AppointmentsApi.Domain.Entities;
using AppointmentsApi.Domain.Enum;
using AppointmentsApi.Domain.Exceptions;

namespace AppointmentsApi.Application.Appointments;

internal static class AppointmentRules
{
    public static void EnsureScheduled(AppointmentEntity appointment)
    {
        if (appointment.Status != AppointmentStatus.Scheduled)
            throw new ConflictException("Only a scheduled appointment can be changed.");
    }
}
