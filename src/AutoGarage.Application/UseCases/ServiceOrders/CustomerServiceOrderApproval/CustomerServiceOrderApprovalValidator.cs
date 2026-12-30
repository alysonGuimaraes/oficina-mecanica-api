using AutoGarage.Application.Commands.ServiceOrders;
using FluentValidation;

namespace AutoGarage.Application.UseCases.ServiceOrders.CustomerServiceOrderApproval;

public class CustomerServiceOrderApprovalValidator : AbstractValidator<CustomerServiceOrderApprovalCommand>
{
    public CustomerServiceOrderApprovalValidator()
    {
        RuleFor(c => c.Approved)
            .NotNull()
            .WithMessage("The approved field is required.");
    }
}
