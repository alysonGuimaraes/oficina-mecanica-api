using AutoGarage.Domain.Common.Exceptions;
using AutoGarage.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace AutoGarage.Infrastructure.Persistence;

public class WorkUnit : IUnitWork
{
    private readonly AppDbContext _dbContext;

    public WorkUnit(AppDbContext dbContext) => _dbContext = dbContext;

    public async Task Commit()
    {
        try
        {
            await _dbContext.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            // Quando o SaveChanges falha, toda a transação é revertida: nenhum saldo
            // nem status fica pela metade.
            throw new ConcurrencyConflictException();
        }
    }
}
