using AutoGarage.Application.Commands.ServiceOrders;
using AutoGarage.Communication.Responses.ServiceOrders;

namespace AutoGarage.Application.UseCases.ServiceOrders.CustomerServiceOrderApproval;

public interface ICustomerServiceOrderApprovalUseCase
{
    Task<ServiceOrderApprovalResponse> Handle(CustomerServiceOrderApprovalCommand command, CancellationToken cancellationToken);
}
