using AutoGarage.Communication.Responses.ServiceOrders;
using AutoGarage.Domain.Enums.ServiceOrders;
using AutoGarage.Domain.Repositories.ServiceOrders.ServiceOrders;
using MapsterMapper;

namespace AutoGarage.Application.UseCases.ServiceOrders.ListPublicServiceOrders;

public class ListPublicServiceOrdersUseCase : IListPublicServiceOrdersUseCase
{
    private readonly IServiceOrderReadOnlyRepository _serviceOrderReadOnlyRepository;
    private readonly IMapper _mapper;

    public ListPublicServiceOrdersUseCase(
        IServiceOrderReadOnlyRepository serviceOrderReadOnlyRepository,
        IMapper mapper)
    {
        _serviceOrderReadOnlyRepository = serviceOrderReadOnlyRepository;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<ServiceOrderResponse>> Handle(Guid customerId, CancellationToken cancellationToken)
    {
        var orders = await _serviceOrderReadOnlyRepository.GetAllByCustomerExcludingStatus(
            customerId,
            ServiceOrderStatus.DELIVERED,
            cancellationToken);

        return _mapper.Map<List<ServiceOrderResponse>>(orders);
    }
}
