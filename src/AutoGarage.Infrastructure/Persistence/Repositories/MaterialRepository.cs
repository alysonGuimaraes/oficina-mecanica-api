using AutoGarage.Domain.Entities;
using AutoGarage.Domain.Repositories.Materials;
using AutoGarage.Domain.Shared;
using Microsoft.EntityFrameworkCore;

namespace AutoGarage.Infrastructure.Persistence.Repositories;

public class MaterialRepository : IMaterialReadOnlyRepository, IMaterialWriteOnlyRepository
{
    private readonly AppDbContext _context;

    public MaterialRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<bool> ExistsByName(string name, CancellationToken cancellationToken)
    {
        return await _context.Materials
            .AnyAsync(m => m.Name == name, cancellationToken);
    }

    public async Task<IReadOnlyList<Material>> GetByStatus(EntityStatus status, CancellationToken cancellationToken)
    {
        return await _context.Materials
            .AsNoTracking()
            .Where(m => m.Status == status)
            .OrderBy(m => m.CreatedAt)
            .ThenBy(m => m.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<Material?> GetById(Guid id, CancellationToken cancellationToken)
    {
        // Rastreada de propósito: o EF guarda o xmin lido e o usa no UPDATE (controle de concorrência).
        return await _context.Materials
            .FirstOrDefaultAsync(m => m.Id == id, cancellationToken);
    }

    public async Task<bool> ExistsByNameExcludingId(string name, Guid id, CancellationToken cancellationToken)
    {
        return await _context.Materials
            .AnyAsync(m => m.Id != id && m.Name == name, cancellationToken);
    }

    public Task Update(Material material, CancellationToken cancellationToken)
    {
        _context.Materials.Update(material);

        return Task.CompletedTask;
    }

    public async Task<IReadOnlyList<Material>> GetLowStockByStatus(EntityStatus status, CancellationToken cancellationToken)
    {
        return await _context.Materials
            .AsNoTracking()
            .Where(m => m.Status == status && m.StockQuantity < m.StockMinimum)
            .OrderBy(m => m.CreatedAt)
            .ThenBy(m => m.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task Add(Material material, CancellationToken cancellationToken)
    {
        await _context.Materials.AddAsync(material, cancellationToken);
    }
}
