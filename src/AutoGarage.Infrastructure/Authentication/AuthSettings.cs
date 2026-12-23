namespace AutoGarage.Infrastructure.Authentication;

// Settings:Auth. One issuer and one lifetime for both kinds of token. Each kind has its own audience and key,
// and the pair (audience, key) is what separates them: a token is accepted only by the scheme that matches both.
public class AuthSettings
{
    public string Issuer { get; set; } = string.Empty;

    public int ExpiresInMinutes { get; set; } = 15;

    public string EmployeeAudience { get; set; } = string.Empty;

    public string CustomerAudience { get; set; } = string.Empty;

    public string EmployeeKey { get; set; } = string.Empty;

    public string CustomerKey { get; set; } = string.Empty;

    public JwtSettings ForEmployees() => new()
    {
        Key = EmployeeKey,
        Issuer = Issuer,
        Audience = EmployeeAudience,
        ExpiresInMinutes = ExpiresInMinutes
    };

    public JwtSettings ForCustomers() => new()
    {
        Key = CustomerKey,
        Issuer = Issuer,
        Audience = CustomerAudience,
        ExpiresInMinutes = ExpiresInMinutes
    };
}
