using AutoGarage.Api.Authentication;
using AutoGarage.Api.Controllers.ServiceOrders;
using Microsoft.AspNetCore.Authorization;
using Shouldly;

namespace AutoGarage.IntegrationTests.Authentication;

// The customer service order routes are no longer anonymous: they need a customer token.
// The endpoint-level HTTP check runs after deploy (smoke test); this verifies the attributes that enforce it.
public class CustomerServiceOrdersAuthorizationTests
{
    [Fact]
    public void Controller_RequiresCustomerPolicy()
    {
        var authorize = typeof(CustomerServiceOrdersController)
            .GetCustomAttributes(typeof(AuthorizeAttribute), inherit: true)
            .Cast<AuthorizeAttribute>()
            .ToList();

        authorize.Count.ShouldBe(1);
        authorize[0].Policy.ShouldBe(JwtAuthenticationSetup.CustomerPolicy);
    }

    [Fact]
    public void Controller_IsNotAnonymous()
    {
        typeof(CustomerServiceOrdersController)
            .GetCustomAttributes(typeof(AllowAnonymousAttribute), inherit: true)
            .ShouldBeEmpty();
    }
}
