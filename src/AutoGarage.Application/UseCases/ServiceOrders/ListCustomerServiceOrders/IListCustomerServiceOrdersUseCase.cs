using AutoGarage.Communication.Responses.ServiceOrders;

namespace AutoGarage.Application.UseCases.ServiceOrders.ListCustomerServiceOrders;

public interface IListCustomerServiceOrdersUseCase
{
    Task<IReadOnlyList<ServiceOrderResponse>> Handle(Guid customerId, CancellationToken cancellationToken);
}
