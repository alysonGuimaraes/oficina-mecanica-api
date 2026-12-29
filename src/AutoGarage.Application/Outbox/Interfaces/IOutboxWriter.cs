using AutoGarage.Application.Outbox.Models;

namespace AutoGarage.Application.Outbox.Interfaces;

public interface IOutboxWriter
{
    Task Add(OutboxMessage message, CancellationToken cancellationToken);
}
