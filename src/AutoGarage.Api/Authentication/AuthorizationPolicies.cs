namespace AutoGarage.Api.Authentication;

// Role policies for employee routes. The "role" claim holds the EmployeeRole name.
// ADMIN is allowed everywhere, so each policy lists it next to the role it serves.
public static class AuthorizationPolicies
{
    public const string Mechanic = "Mechanic";
    public const string Attendant = "Attendant";

    public const string MechanicRole = "MECHANIC";
    public const string AttendantRole = "ATTENDANT";
    public const string AdminRole = "ADMIN";
}
