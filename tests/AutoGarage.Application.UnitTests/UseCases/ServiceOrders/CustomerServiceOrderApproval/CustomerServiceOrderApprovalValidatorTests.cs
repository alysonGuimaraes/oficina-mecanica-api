using AutoGarage.Application.Commands.ServiceOrders;
using AutoGarage.Application.UseCases.ServiceOrders.CustomerServiceOrderApproval;
using Shouldly;

namespace AutoGarage.Application.UnitTests.UseCases.ServiceOrders.CustomerServiceOrderApproval;

public class CustomerServiceOrderApprovalValidatorTests
{
    [Fact]
    public void Validate_NullApproved_ShouldFail()
    {
        var command = new CustomerServiceOrderApprovalCommand(Guid.NewGuid().ToString(), null, Guid.NewGuid());

        var result = new CustomerServiceOrderApprovalValidator().Validate(command);

        result.IsValid.ShouldBeFalse();
        result.Errors.Select(e => e.ErrorMessage).ShouldContain("The approved field is required.");
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Validate_TrueOrFalse_ShouldPass(bool approved)
    {
        var command = new CustomerServiceOrderApprovalCommand(Guid.NewGuid().ToString(), approved, Guid.NewGuid());

        var result = new CustomerServiceOrderApprovalValidator().Validate(command);

        result.IsValid.ShouldBeTrue();
    }
}
