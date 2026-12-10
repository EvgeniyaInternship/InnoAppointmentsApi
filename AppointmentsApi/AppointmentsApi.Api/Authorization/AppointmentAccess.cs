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

    public static (Guid? OwnerDoctorId, Guid? OwnerPatientId)? ListOwners(ClaimsPrincipal user)
    {
        if (!TryLimit(user, out var subjectId, out var isDoctor, out var isPatient))
            return (null, null);

        if (subjectId == Guid.Empty)
            return null;

        return (isDoctor ? subjectId : null, isPatient ? subjectId : null);
    }

    public static CreateAppointmentCommand LimitCreate(ClaimsPrincipal user, CreateAppointmentCommand command)
    {
        if (!TryLimit(user, out var subjectId, out var isDoctor, out var isPatient))
            return command;

        if (subjectId == Guid.Empty)
            throw new ForbiddenException("You cannot create this appointment.");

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
