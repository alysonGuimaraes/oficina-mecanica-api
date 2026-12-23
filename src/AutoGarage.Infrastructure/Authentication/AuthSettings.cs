namespace AutoGarage.Infrastructure.Authentication;

// Settings:Auth. Each kind of token has its own issuer (the URL of the function that issues it), audience and key.
// The lifetime is shared. A token is accepted only by the scheme whose issuer, audience and key all match.
public class AuthSettings
{
    public string EmployeeIssuer { get; set; } = string.Empty;

    public string CustomerIssuer { get; set; } = string.Empty;

    public int ExpiresInMinutes { get; set; } = 15;

    public string EmployeeAudience { get; set; } = string.Empty;

    public string CustomerAudience { get; set; } = string.Empty;

    public string EmployeeKey { get; set; } = string.Empty;

    public string CustomerKey { get; set; } = string.Empty;

    public JwtSettings ForEmployees() => new()
    {
        Key = EmployeeKey,
        Issuer = EmployeeIssuer,
        Audience = EmployeeAudience,
        ExpiresInMinutes = ExpiresInMinutes
    };

    public JwtSettings ForCustomers() => new()
    {
        Key = CustomerKey,
        Issuer = CustomerIssuer,
        Audience = CustomerAudience,
        ExpiresInMinutes = ExpiresInMinutes
    };
}
