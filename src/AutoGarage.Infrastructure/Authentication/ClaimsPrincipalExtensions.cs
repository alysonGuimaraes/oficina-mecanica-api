using AutoGarage.Domain.Exceptions.Auth.Exceptions;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace AutoGarage.Infrastructure.Authentication;

public static class ClaimsPrincipalExtensions
{
    // The customer is the token subject. Clients cannot choose it, and a token without a valid id is refused.
    public static Guid GetCustomerId(this ClaimsPrincipal user)
    {
        var subject = user.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;

        if (!Guid.TryParse(subject, out var customerId))
        {
            throw new MissingCustomerIdentityException();
        }

        return customerId;
    }

    // The acting employee is the token subject. Clients cannot choose it.
    public static string GetEmployeeId(this ClaimsPrincipal user)
    {
        var subject = user.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;

        if (string.IsNullOrWhiteSpace(subject))
        {
            throw new MissingEmployeeIdentityException();
        }

        return subject;
    }
}
