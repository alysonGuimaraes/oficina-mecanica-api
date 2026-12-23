using AutoGarage.Api.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Shouldly;
using System.Security.Claims;

namespace AutoGarage.IntegrationTests.Authentication;

public class RolePoliciesTests
{
    [Theory]
    [InlineData("MECHANIC", true)]
    [InlineData("ADMIN", true)]
    [InlineData("ATTENDANT", false)]
    [InlineData("CUSTOMER", false)]
    public async Task Mechanic_Policy_AllowsOnlyMechanicsAndAdmins(string role, bool allowed)
    {
        (await Authorize(role, AuthorizationPolicies.Mechanic)).ShouldBe(allowed);
    }

    [Theory]
    [InlineData("ATTENDANT", true)]
    [InlineData("ADMIN", true)]
    [InlineData("MECHANIC", false)]
    [InlineData("CUSTOMER", false)]
    public async Task Attendant_Policy_AllowsOnlyAttendantsAndAdmins(string role, bool allowed)
    {
        (await Authorize(role, AuthorizationPolicies.Attendant)).ShouldBe(allowed);
    }

    [Fact]
    public async Task Policies_RefuseAnonymousPrincipal()
    {
        var anonymous = new ClaimsPrincipal(new ClaimsIdentity());

        (await Check(anonymous, AuthorizationPolicies.Mechanic)).Succeeded.ShouldBeFalse();
        (await Check(anonymous, AuthorizationPolicies.Attendant)).Succeeded.ShouldBeFalse();
    }

    private static async Task<bool> Authorize(string role, string policy)
    {
        var user = new ClaimsPrincipal(new ClaimsIdentity(
            [new Claim("role", role), new Claim("sub", "1")], "Bearer"));

        return (await Check(user, policy)).Succeeded;
    }

    private static async Task<AuthorizationResult> Check(ClaimsPrincipal user, string policy)
    {
        var configuration = new ConfigurationBuilder().Build();

        var services = new ServiceCollection();
        services.AddLogging();
        services.AddJwtAuthentication(configuration);
        using var provider = services.BuildServiceProvider();

        var authorization = provider.GetRequiredService<IAuthorizationService>();
        return await authorization.AuthorizeAsync(user, policy);
    }
}
