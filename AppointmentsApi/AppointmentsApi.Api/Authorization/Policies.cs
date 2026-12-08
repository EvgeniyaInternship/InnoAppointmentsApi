using Microsoft.AspNetCore.Authorization;

namespace AppointmentsApi.Api.Authorization;

public static class Policies
{
    public const string Admin = "Admin";
    public const string Receptionist = "Receptionist";
    public const string Doctor = "Doctor";
    public const string Patient = "Patient";
    public const string ScheduleEditors = "ScheduleEditors";

    public static IReadOnlyList<string> AccountRoles = [Admin, Receptionist, Doctor, Patient];

    public static void AddAppointmentsPolicies(this AuthorizationOptions options)
    {
        options.FallbackPolicy = new AuthorizationPolicyBuilder()
            .RequireAuthenticatedUser()
            .Build();

        options.AddPolicy(ScheduleEditors, policy => policy.RequireRole(Admin, Doctor));
    }
}
