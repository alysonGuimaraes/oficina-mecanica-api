using AutoGarage.Infrastructure.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;
using System.Security.Cryptography;

namespace AutoGarage.Api.Authentication;

public static class JwtAuthenticationSetup
{
    // Employee tokens: issued and validated by the API (Settings:Auth). Default scheme.
    public const string EmployeeScheme = JwtBearerDefaults.AuthenticationScheme;

    // Customer tokens: issued by the authentication function (Settings:Auth), validated here.
    public const string CustomerScheme = "Customer";

    // Policy for routes that only a customer may call. Employee tokens never pass it.
    public const string CustomerPolicy = "Customer";

    public const string CustomerRoleClaim = "CUSTOMER";

    // Every endpoint requires an authenticated employee unless it is explicitly anonymous (login, health, public lookup).
    public static IServiceCollection AddJwtAuthentication(this IServiceCollection services, IConfiguration configuration)
    {
        var auth = configuration.GetSection("Settings:Auth").Get<AuthSettings>() ?? new AuthSettings();

        services
            .AddAuthentication(EmployeeScheme)
            .AddJwtBearer(EmployeeScheme, options =>
            {
                // Keep the token claim names as issued ("sub", not the .NET NameIdentifier mapping).
                options.MapInboundClaims = false;
                options.TokenValidationParameters = JwtTokenValidation.Create(auth.ForEmployees());
            })
            .AddJwtBearer(CustomerScheme, options =>
            {
                options.MapInboundClaims = false;
                options.TokenValidationParameters = CustomerValidation(auth.ForCustomers());
            });

        var employeePolicy = new AuthorizationPolicyBuilder(EmployeeScheme)
            .RequireAuthenticatedUser()
            .Build();

        services.AddAuthorization(options =>
        {
            options.DefaultPolicy = employeePolicy;
            options.FallbackPolicy = employeePolicy;

            options.AddPolicy(AuthorizationPolicies.Mechanic, policy => policy
                .AddAuthenticationSchemes(EmployeeScheme)
                .RequireAuthenticatedUser()
                .RequireClaim("role", AuthorizationPolicies.MechanicRole, AuthorizationPolicies.AdminRole));

            options.AddPolicy(AuthorizationPolicies.Attendant, policy => policy
                .AddAuthenticationSchemes(EmployeeScheme)
                .RequireAuthenticatedUser()
                .RequireClaim("role", AuthorizationPolicies.AttendantRole, AuthorizationPolicies.AdminRole));

            options.AddPolicy(CustomerPolicy, policy => policy
                .AddAuthenticationSchemes(CustomerScheme)
                .RequireAuthenticatedUser()
                .RequireClaim("role", CustomerRoleClaim));
        });

        return services;
    }

    // The customer scheme needs its own key, issuer and audience, and all three must match together.
    // Without a configured key, the scheme still exists but uses a random key that nobody holds, so it
    // refuses every token. This keeps the API closed until the key is provisioned.
    private static TokenValidationParameters CustomerValidation(JwtSettings customer)
    {
        if (string.IsNullOrWhiteSpace(customer.Key))
        {
            return JwtTokenValidation.Create(new JwtSettings
            {
                Key = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32)),
                Issuer = string.Empty,
                Audience = string.Empty
            });
        }

        return JwtTokenValidation.Create(customer);
    }
}
