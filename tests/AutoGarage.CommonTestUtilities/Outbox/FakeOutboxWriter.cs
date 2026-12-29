using AutoGarage.Application.Outbox.Interfaces;
using AutoGarage.Application.Outbox.Models;

namespace AutoGarage.CommonTestUtilities.Outbox;

// In-memory outbox: records every message added, or fails with ThrowOnAdd when configured.
public class FakeOutboxWriter : IOutboxWriter
{
    private readonly List<OutboxMessage> _messages = [];

    public IReadOnlyList<OutboxMessage> Messages => _messages;

    public Exception? ThrowOnAdd { get; set; }

    public Task Add(OutboxMessage message, CancellationToken cancellationToken)
    {
        if (ThrowOnAdd is not null)
        {
            throw ThrowOnAdd;
        }

        _messages.Add(message);

        return Task.CompletedTask;
    }
}
