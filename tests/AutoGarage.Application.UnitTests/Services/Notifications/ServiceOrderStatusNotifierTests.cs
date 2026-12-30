using AutoGarage.Application.Outbox.Enums;
using AutoGarage.Application.Services.Notifications;
using AutoGarage.CommonTestUtilities.Outbox;
using AutoGarage.CommonTestUtilities.Repositories.Customers;
using AutoGarage.Domain.Entities;
using AutoGarage.Domain.Enums.ServiceOrders;
using AutoGarage.Domain.ValueObjects;
using Microsoft.Extensions.Logging.Abstractions;
using Shouldly;

namespace AutoGarage.Application.UnitTests.Services.Notifications;

public class ServiceOrderStatusNotifierTests
{
    private const string CustomerDocument = "529.982.247-25";

    [Fact]
    public async Task NotifyAsync_Transition_ShouldQueueEmailToCustomerWithOrderIdAndStatusChange()
    {
        var customer = Customer.Create("Ana", new Document(CustomerDocument), "ana@autogarage.local", "41", "999990001");
        var order = ServiceOrder.Create(customer.Id, Guid.NewGuid());
        var history = ServiceOrderStatusHistory.ForStatusChange(order.Id, ServiceOrderStatus.AWAITING_APPROVAL, ServiceOrderStatus.IN_EXECUTION, Guid.NewGuid());
        var outbox = new FakeOutboxWriter();
        var sut = CreateSut(outbox, customer);

        await sut.NotifyAsync(order, history, CancellationToken.None);

        outbox.Messages.Count.ShouldBe(1);
        var message = outbox.Messages[0];
        message.Channel.ShouldBe(OutboxChannel.EMAIL);
        message.Recipient.ShouldBe("ana@autogarage.local");
        message.Subject.ShouldBe($"Ordem de serviço {order.Id}: status atualizado");
        message.Body.ShouldContain(order.Id.ToString());
        message.Body.ShouldContain("de Aguardando Aprovação para Em Execução");
    }

    [Fact]
    public async Task NotifyAsync_Creation_ShouldQueueReceivedMessage()
    {
        var customer = Customer.Create("Ana", new Document(CustomerDocument), "ana@autogarage.local", "41", "999990001");
        var order = ServiceOrder.Create(customer.Id, Guid.NewGuid());
        var history = ServiceOrderStatusHistory.ForStatusChange(order.Id, null, ServiceOrderStatus.RECEIVED, Guid.NewGuid());
        var outbox = new FakeOutboxWriter();
        var sut = CreateSut(outbox, customer);

        await sut.NotifyAsync(order, history, CancellationToken.None);

        outbox.Messages.Count.ShouldBe(1);
        outbox.Messages[0].Subject.ShouldBe($"Ordem de serviço {order.Id}: recebida");
        outbox.Messages[0].Body.ShouldContain($"A sua ordem de serviço {order.Id} foi recebida.");
    }

    [Fact]
    public async Task NotifyAsync_CustomerNotFound_ShouldNotAddMessage()
    {
        var order = ServiceOrder.Create(Guid.NewGuid(), Guid.NewGuid());
        var history = ServiceOrderStatusHistory.ForStatusChange(order.Id, ServiceOrderStatus.IN_DIAGNOSIS, ServiceOrderStatus.AWAITING_APPROVAL, Guid.NewGuid());
        var outbox = new FakeOutboxWriter();
        var sut = CreateSut(outbox);

        await sut.NotifyAsync(order, history, CancellationToken.None);

        outbox.Messages.ShouldBeEmpty();
    }

    [Fact]
    public async Task NotifyAsync_WriterThrows_ShouldPropagate()
    {
        var customer = Customer.Create("Ana", new Document(CustomerDocument), "ana@autogarage.local", "41", "999990001");
        var order = ServiceOrder.Create(customer.Id, Guid.NewGuid());
        var history = ServiceOrderStatusHistory.ForStatusChange(order.Id, ServiceOrderStatus.IN_DIAGNOSIS, ServiceOrderStatus.AWAITING_APPROVAL, Guid.NewGuid());
        var failure = new InvalidOperationException("outbox unavailable");
        var outbox = new FakeOutboxWriter { ThrowOnAdd = failure };
        var sut = CreateSut(outbox, customer);

        var thrown = await Should.ThrowAsync<InvalidOperationException>(() => sut.NotifyAsync(order, history, CancellationToken.None));

        thrown.ShouldBeSameAs(failure);
        outbox.Messages.ShouldBeEmpty();
    }

    [Fact]
    public async Task NotifyAsync_MessageNeverContainsDocument()
    {
        var customer = Customer.Create("Ana", new Document(CustomerDocument), "ana@autogarage.local", "41", "999990001");
        var order = ServiceOrder.Create(customer.Id, Guid.NewGuid());
        var history = ServiceOrderStatusHistory.ForStatusChange(order.Id, null, ServiceOrderStatus.RECEIVED, Guid.NewGuid());
        var outbox = new FakeOutboxWriter();
        var sut = CreateSut(outbox, customer);

        await sut.NotifyAsync(order, history, CancellationToken.None);

        var message = outbox.Messages[0];
        message.Subject.ShouldNotContain("529.982.247-25");
        message.Body.ShouldNotContain("529.982.247-25");
        message.Body.ShouldNotContain("52998224725");
    }

    [Fact]
    public async Task NotifyAsync_NotificationsDisabled_ShouldNotQueueAnything()
    {
        var customer = Customer.Create("Ana", new Document(CustomerDocument), "ana@autogarage.local", "41", "999990001");
        var order = ServiceOrder.Create(customer.Id, Guid.NewGuid());
        var history = ServiceOrderStatusHistory.ForStatusChange(order.Id, null, ServiceOrderStatus.RECEIVED, Guid.NewGuid());
        var outbox = new FakeOutboxWriter();
        var sut = CreateSut(outbox, [customer], enabled: false);

        await sut.NotifyAsync(order, history, CancellationToken.None);

        outbox.Messages.ShouldBeEmpty();
    }

    private static ServiceOrderStatusNotifier CreateSut(FakeOutboxWriter outbox, params Customer[] customers) =>
        CreateSut(outbox, customers, enabled: true);

    private static ServiceOrderStatusNotifier CreateSut(FakeOutboxWriter outbox, Customer[] customers, bool enabled)
    {
        var customerRepository = new FakeCustomerRepository();
        foreach (var customer in customers)
        {
            customerRepository.WithCustomer(customer);
        }

        return new ServiceOrderStatusNotifier(
            customerRepository,
            outbox,
            new NotificationSettings(enabled),
            NullLogger<ServiceOrderStatusNotifier>.Instance);
    }
}
