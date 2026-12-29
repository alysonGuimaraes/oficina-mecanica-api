using AutoGarage.Application.Outbox.Interfaces;
using AutoGarage.Application.Outbox.Models;

namespace AutoGarage.Infrastructure.Persistence.Repositories;

// Só insere. O Commit do IUnitWork faz o SaveChanges, junto com a mudança de status.
public class OutboxWriter : IOutboxWriter
{
    private readonly AppDbContext _context;

    public OutboxWriter(AppDbContext context)
    {
        _context = context;
    }

    public async Task Add(OutboxMessage message, CancellationToken cancellationToken)
    {
        await _context.OutboxMessages.AddAsync(message, cancellationToken);
    }
}
