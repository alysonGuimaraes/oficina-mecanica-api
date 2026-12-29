using AutoGarage.Application.Outbox.Enums;
using AutoGarage.Application.Outbox.Interfaces;
using AutoGarage.Application.Outbox.Models;
using AutoGarage.Domain.Entities;
using AutoGarage.Domain.Repositories.Customers;
using Microsoft.Extensions.Logging;

namespace AutoGarage.Application.Services.Notifications;

public class ServiceOrderStatusNotifier : IServiceOrderStatusNotifier
{
    private readonly ICustomerReadOnlyRepository _customerReadOnlyRepository;
    private readonly IOutboxWriter _outboxWriter;
    private readonly NotificationSettings _settings;
    private readonly ILogger<ServiceOrderStatusNotifier> _logger;

    public ServiceOrderStatusNotifier(
        ICustomerReadOnlyRepository customerReadOnlyRepository,
        IOutboxWriter outboxWriter,
        NotificationSettings settings,
        ILogger<ServiceOrderStatusNotifier> logger)
    {
        _customerReadOnlyRepository = customerReadOnlyRepository;
        _outboxWriter = outboxWriter;
        _settings = settings;
        _logger = logger;
    }

    // Grava a mensagem na outbox. Não envia nada: o envio é feito pela função de notificações, depois do commit.
    // Exceções do IOutboxWriter propagam de propósito: sem a linha da outbox, o caso de uso não commita o status.
    public async Task NotifyAsync(ServiceOrder order, ServiceOrderStatusHistory history, CancellationToken cancellationToken)
    {
        if (!_settings.Enabled)
        {
            return;
        }

        var customer = await _customerReadOnlyRepository.GetById(order.CustomerId, cancellationToken);

        if (customer is null)
        {
            _logger.LogWarning("No status message queued for service order {OrderId}: customer not found.", order.Id);
            return;
        }

        var (subject, body) = history.FromStatus is null
            ? BuildCreationContent(order, customer.Name)
            : BuildTransitionContent(order, history, customer.Name);

        var message = OutboxMessage.Create(OutboxChannel.EMAIL, customer.Email, subject, body, DateTime.UtcNow);

        await _outboxWriter.Add(message, cancellationToken);
    }

    private static (string Subject, string Body) BuildCreationContent(ServiceOrder order, string toName) =>
        (
            $"Ordem de serviço {order.Id}: recebida",
            $"Olá, {toName}.\n\nA sua ordem de serviço {order.Id} foi recebida.\n"
        );

    private static (string Subject, string Body) BuildTransitionContent(ServiceOrder order, ServiceOrderStatusHistory history, string toName)
    {
        var from = ServiceOrderStatusLabels.For(history.FromStatus!.Value);
        var to = ServiceOrderStatusLabels.For(history.ToStatus!.Value);

        return (
            $"Ordem de serviço {order.Id}: status atualizado",
            $"Olá, {toName}.\n\nA situação da sua ordem de serviço {order.Id} mudou de {from} para {to}.\n"
        );
    }
}
