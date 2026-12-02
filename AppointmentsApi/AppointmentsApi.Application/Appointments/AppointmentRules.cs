using AppointmentsApi.Domain.Entities;
using AppointmentsApi.Domain.Enum;

namespace AppointmentsApi.Application.Appointments;

internal static class AppointmentRules
{
    public static void EnsureScheduled(AppointmentEntity appointment)
    {
        if (appointment.Status != AppointmentStatus.Scheduled)
            throw new InvalidOperationException("Only a scheduled appointment can be changed.");
    }
}
