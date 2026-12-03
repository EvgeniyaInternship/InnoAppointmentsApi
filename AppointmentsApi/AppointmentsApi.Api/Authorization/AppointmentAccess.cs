using AppointmentsApi.Application.Appointments.Requests;
using AppointmentsApi.Domain.Exceptions;
using System.Security.Claims;

namespace AppointmentsApi.Api.Authorization;

public static class AppointmentAccess
{
    public static bool CanView(ClaimsPrincipal user, Guid doctorId, Guid patientId)
    {
        if (!TryLimit(user, out var subjectId, out var isDoctor, out var isPatient))
            return true;

        return (isDoctor && subjectId == doctorId) || (isPatient && subjectId == patientId);
    }

    public static bool CanTreat(ClaimsPrincipal user, Guid doctorId)
    {
        if (!TryLimit(user, out var subjectId, out var isDoctor, out _))
            return true;

        return isDoctor && subjectId == doctorId;
    }

    public static (bool Allowed, Guid? OwnerDoctorId, Guid? OwnerPatientId) ListOwners(ClaimsPrincipal user)
    {
        if (!TryLimit(user, out var subjectId, out var isDoctor, out var isPatient))
            return (true, null, null);

        if (subjectId == Guid.Empty)
            return (false, null, null);

        Guid? ownerDoctorId = isDoctor ? subjectId : null;
        Guid? ownerPatientId = isPatient ? subjectId : null;
        return (ownerDoctorId is not null || ownerPatientId is not null, ownerDoctorId, ownerPatientId);
    }

    public static BookAppointmentCommand LimitBooking(ClaimsPrincipal user, BookAppointmentCommand command)
    {
        if (!TryLimit(user, out var subjectId, out var isDoctor, out var isPatient))
            return command;

        if (subjectId == Guid.Empty)
            throw new ForbiddenException("You cannot book this appointment.");

        return command with
        {
            DoctorId = isDoctor ? subjectId : command.DoctorId,
            PatientId = isPatient ? subjectId : command.PatientId
        };
    }

    private static bool TryLimit(ClaimsPrincipal user, out Guid subjectId, out bool isDoctor, out bool isPatient)
    {
        isDoctor = user.IsInRole(Policies.Doctor);
        isPatient = user.IsInRole(Policies.Patient);
        subjectId = Guid.Empty;
        if (!isDoctor && !isPatient)
            return false;

        var subject = user.FindFirstValue("sub");
        if (Guid.TryParse(subject, out var parsed) && parsed != Guid.Empty)
            subjectId = parsed;

        return true;
    }
}
