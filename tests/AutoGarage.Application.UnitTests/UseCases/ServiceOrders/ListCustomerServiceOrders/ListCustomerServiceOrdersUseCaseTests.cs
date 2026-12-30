using AutoGarage.Application.UseCases.ServiceOrders.ListCustomerServiceOrders;
using AutoGarage.CommonTestUtilities.Mapper;
using AutoGarage.CommonTestUtilities.Repositories.ServiceOrders;
using AutoGarage.Domain.Entities;
using AutoGarage.Domain.Enums.ServiceOrders;
using AutoGarage.Domain.ValueObjects;
using Shouldly;

namespace AutoGarage.Application.UnitTests.UseCases.ServiceOrders.ListCustomerServiceOrders;

public class ListCustomerServiceOrdersUseCaseTests
{
    [Fact]
    public async Task Handle_CustomerWithOrders_ShouldReturnOrdersExceptDelivered()
    {
        var customer = CreateCustomer("39053344705");
        var received = ServiceOrder.Create(customer.Id, Guid.NewGuid());
        var cancelled = ServiceOrder.Create(customer.Id, Guid.NewGuid());
        cancelled.Cancel("motivo", Guid.NewGuid());
        var delivered = ServiceOrder.Create(customer.Id, Guid.NewGuid());
        delivered.Cancel("motivo", Guid.NewGuid());
        delivered.ChangeStatus(ServiceOrderStatus.DELIVERED, Guid.NewGuid());
        var sut = CreateSut([received, cancelled, delivered]);

        var result = await sut.UseCase.Handle(customer.Id, CancellationToken.None);

        result.Count.ShouldBe(2);
        var expectedIds = new[] { received, cancelled }
            .OrderBy(o => o.Status)
            .ThenBy(o => o.CreatedAt)
            .ThenBy(o => o.Id)
            .Select(o => o.Id)
            .ToList();
        result.Select(o => o.Id).ToList().ShouldBe(expectedIds);
        result.Any(r => r.Status == ServiceOrderStatus.DELIVERED).ShouldBeFalse();
    }

    [Fact]
    public async Task Handle_OtherCustomersOrders_ShouldNotBeReturned()
    {
        var customerId = Guid.NewGuid();
        var otherCustomerId = Guid.NewGuid();
        var ownOrder = ServiceOrder.Create(customerId, Guid.NewGuid());
        var otherOrder = ServiceOrder.Create(otherCustomerId, Guid.NewGuid());
        var sut = CreateSut([ownOrder, otherOrder]);

        var result = await sut.UseCase.Handle(customerId, CancellationToken.None);

        result.Count.ShouldBe(1);
        result[0].Id.ShouldBe(ownOrder.Id);
    }

    [Fact]
    public async Task Handle_CustomerWithOnlyDeliveredOrders_ShouldReturnEmptyList()
    {
        var customerId = Guid.NewGuid();
        var delivered = ServiceOrder.Create(customerId, Guid.NewGuid());
        delivered.Cancel("motivo", Guid.NewGuid());
        delivered.ChangeStatus(ServiceOrderStatus.DELIVERED, Guid.NewGuid());
        var sut = CreateSut([delivered]);

        var result = await sut.UseCase.Handle(customerId, CancellationToken.None);

        result.ShouldBeEmpty();
    }

    [Fact]
    public async Task Handle_CustomerWithoutOrders_ShouldReturnEmptyList()
    {
        var sut = CreateSut([]);

        var result = await sut.UseCase.Handle(Guid.NewGuid(), CancellationToken.None);

        result.ShouldBeEmpty();
    }

    private static Customer CreateCustomer(string document)
    {
        return Customer.Create("John", new Document(document), "john@autogarage.com", "41", "999999999");
    }

    private static ListCustomerServiceOrdersUseCaseSut CreateSut(IEnumerable<ServiceOrder> orders)
    {
        var serviceOrderRepository = new FakeServiceOrderRepository();
        foreach (var order in orders)
        {
            serviceOrderRepository.Add(order, CancellationToken.None).Wait();
        }

        var useCase = new ListCustomerServiceOrdersUseCase(serviceOrderRepository, MapperBuilder.Build());

        return new ListCustomerServiceOrdersUseCaseSut(useCase);
    }

    private sealed record ListCustomerServiceOrdersUseCaseSut(ListCustomerServiceOrdersUseCase UseCase);
}
