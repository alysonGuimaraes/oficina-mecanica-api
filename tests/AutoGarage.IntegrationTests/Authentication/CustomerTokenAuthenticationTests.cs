using AutoGarage.Api.Authentication;
using AutoGarage.Domain.Entities;
using AutoGarage.Domain.Enums.Employees;
using AutoGarage.Infrastructure.Authentication;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Shouldly;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace AutoGarage.IntegrationTests.Authentication;

public class CustomerTokenAuthenticationTests
{
    private const string EmployeeKey = "employee-test-jwt-key-with-enough-length-0123456789";
    private const string CustomerKey = "customer-test-jwt-key-with-enough-length-0123456789";
    private const string EmployeeIssuer = "autogarage";
    private const string CustomerIssuer = "https://auth-customer.example/auth_customer";
    private const string EmployeeAudience = "autogarage-api";
    private const string CustomerAudience = "autogarage-customer";

    [Fact]
    public async Task CustomerToken_IsAccepted_ByCustomerScheme()
    {
        var provider = BuildProvider(CustomerKey);
        var token = CustomerToken(CustomerKey, CustomerIssuer, CustomerAudience);

        var result = await Authenticate(provider, token, JwtAuthenticationSetup.CustomerScheme);

        result.Succeeded.ShouldBeTrue();
        result.Principal!.FindFirst("role")?.Value.ShouldBe("CUSTOMER");
        result.Principal.FindFirst(JwtRegisteredClaimNames.Sub)?.Value.ShouldBe("42");
    }

    [Fact]
    public async Task CustomerToken_IsRefused_ByDefaultEmployeeScheme()
    {
        var provider = BuildProvider(CustomerKey);
        var token = CustomerToken(CustomerKey, CustomerIssuer, CustomerAudience);

        var result = await Authenticate(provider, token, JwtAuthenticationSetup.EmployeeScheme);

        result.Succeeded.ShouldBeFalse();
    }

    [Fact]
    public async Task EmployeeToken_IsRefused_ByCustomerScheme()
    {
        var provider = BuildProvider(CustomerKey);
        var token = EmployeeToken();

        var result = await Authenticate(provider, token, JwtAuthenticationSetup.CustomerScheme);

        result.Succeeded.ShouldBeFalse();
    }

    [Fact]
    public async Task EmployeeToken_IsStillAccepted_ByDefaultEmployeeScheme()
    {
        var provider = BuildProvider(CustomerKey);
        var token = EmployeeToken();

        var result = await Authenticate(provider, token, JwtAuthenticationSetup.EmployeeScheme);

        result.Succeeded.ShouldBeTrue();
    }

    [Fact]
    public async Task CustomerToken_SignedWithEmployeeKey_IsRefused()
    {
        var provider = BuildProvider(CustomerKey);
        var token = CustomerToken(EmployeeKey, CustomerIssuer, CustomerAudience);

        var result = await Authenticate(provider, token, JwtAuthenticationSetup.CustomerScheme);

        result.Succeeded.ShouldBeFalse();
    }

    [Fact]
    public async Task CustomerToken_WithWrongIssuer_IsRefused()
    {
        var provider = BuildProvider(CustomerKey);
        var token = CustomerToken(CustomerKey, "https://another-issuer.example", CustomerAudience);

        var result = await Authenticate(provider, token, JwtAuthenticationSetup.CustomerScheme);

        result.Succeeded.ShouldBeFalse();
    }

    [Fact]
    public async Task CustomerToken_WithEmployeeAudience_IsRefused()
    {
        var provider = BuildProvider(CustomerKey);
        var token = CustomerToken(CustomerKey, CustomerIssuer, EmployeeAudience);

        var result = await Authenticate(provider, token, JwtAuthenticationSetup.CustomerScheme);

        result.Succeeded.ShouldBeFalse();
    }

    [Fact]
    public async Task CustomerToken_IsRefused_WhenCustomerKeyIsNotConfigured()
    {
        var provider = BuildProvider(customerKey: null);
        var token = CustomerToken(CustomerKey, CustomerIssuer, CustomerAudience);

        var result = await Authenticate(provider, token, JwtAuthenticationSetup.CustomerScheme);

        result.Succeeded.ShouldBeFalse();
    }

    [Fact]
    public async Task CustomerPolicy_RequiresCustomerScheme_AndDefaultPolicyRequiresEmployeeScheme()
    {
        var provider = BuildProvider(CustomerKey);
        var policies = provider.GetRequiredService<IAuthorizationPolicyProvider>();

        var customerPolicy = await policies.GetPolicyAsync(JwtAuthenticationSetup.CustomerPolicy);
        customerPolicy!.AuthenticationSchemes.ShouldContain(JwtAuthenticationSetup.CustomerScheme);
        customerPolicy.AuthenticationSchemes.ShouldNotContain(JwtAuthenticationSetup.EmployeeScheme);

        var fallback = provider.GetRequiredService<IOptions<AuthorizationOptions>>().Value.FallbackPolicy!;
        fallback.AuthenticationSchemes.ShouldContain(JwtAuthenticationSetup.EmployeeScheme);
        fallback.AuthenticationSchemes.ShouldNotContain(JwtAuthenticationSetup.CustomerScheme);
    }

    private static ServiceProvider BuildProvider(string? customerKey)
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Settings:Auth:EmployeeIssuer"] = EmployeeIssuer,
                ["Settings:Auth:CustomerIssuer"] = CustomerIssuer,
                ["Settings:Auth:ExpiresInMinutes"] = "15",
                ["Settings:Auth:EmployeeAudience"] = EmployeeAudience,
                ["Settings:Auth:CustomerAudience"] = CustomerAudience,
                ["Settings:Auth:EmployeeKey"] = EmployeeKey,
                ["Settings:Auth:CustomerKey"] = customerKey
            })
            .Build();

        var services = new ServiceCollection();
        services.AddLogging();
        services.AddJwtAuthentication(configuration);
        return services.BuildServiceProvider();
    }

    private static async Task<AuthenticateResult> Authenticate(IServiceProvider provider, string token, string scheme)
    {
        var httpContext = new DefaultHttpContext { RequestServices = provider };
        httpContext.Request.Headers.Authorization = $"Bearer {token}";

        var authentication = provider.GetRequiredService<IAuthenticationService>();
        return await authentication.AuthenticateAsync(httpContext, scheme);
    }

    private static string EmployeeToken()
    {
        var employee = Employee.Create("Ana", "ana@autogarage.local", "hash", EmployeeRole.MECHANIC);
        var settings = new JwtSettings
        {
            Key = EmployeeKey,
            Issuer = EmployeeIssuer,
            Audience = EmployeeAudience,
            ExpiresInMinutes = 15
        };

        return new JwtAccessTokenGenerator(settings).Generate(employee).Token;
    }

    // Shaped like the token the authentication function issues: sub, role, iat, exp, iss, aud, jti.
    private static string CustomerToken(string key, string issuer, string audience)
    {
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, "42"),
            new Claim("role", "CUSTOMER"),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            notBefore: DateTime.UtcNow.AddMinutes(-1),
            expires: DateTime.UtcNow.AddMinutes(10),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
