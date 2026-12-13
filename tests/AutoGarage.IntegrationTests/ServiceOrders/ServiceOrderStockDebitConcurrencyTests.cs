using AutoGarage.Application.Services.ServiceOrders;
using AutoGarage.Domain.Common.Exceptions;
using AutoGarage.Domain.Entities;
using AutoGarage.Domain.Enums.Vehicles;
using AutoGarage.Domain.Repositories.Materials;
using AutoGarage.Domain.Shared;
using AutoGarage.Domain.ValueObjects;
using AutoGarage.Infrastructure.Persistence;
using AutoGarage.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Shouldly;
using Testcontainers.PostgreSql;

namespace AutoGarage.IntegrationTests.ServiceOrders;

// S1: duas baixas simultâneas do mesmo material não podem ser aceitas além do saldo.
// Roda contra PostgreSQL real (Testcontainers), porque o provedor InMemory não tem
// controle de concorrência nem transações reais.
public class ServiceOrderStockDebitConcurrencyTests : IAsyncLifetime
{
    private PostgreSqlContainer _container = null!;
    private string _connectionString = null!;

    public async Task InitializeAsync()
    {
        _container = new PostgreSqlBuilder().WithImage("postgres:15-alpine").Build();
        await _container.StartAsync();
        _connectionString = _container.GetConnectionString();

        await using var context = CreateContext();
        await context.Database.EnsureCreatedAsync();
    }

    public async Task DisposeAsync() => await _container.DisposeAsync();

    [Fact]
    public async Task DebitActiveMaterials_TwoOrdersRequestingMoreThanHalfStockEachAtSameTime_ShouldAllowOnlyOne()
    {
        var customer = Customer.Create("John", new Document("12345678909"), "john@test.com", "41", "999999999");
        var vehicle = Vehicle.Create("Fiat", "Uno", new Plate("ABC1D23"), 2010, VehicleType.CAR, customer.Id);
        var material = Material.Create("PARAFUSO", null, 2.50m, 1);
        material.IncreaseStock(10);
        var orderA = ServiceOrder.Create(customer.Id, vehicle.Id);
        var orderB = ServiceOrder.Create(customer.Id, vehicle.Id);

        await using (var seed = CreateContext())
        {
            seed.Customers.Add(customer);
            seed.Vehicles.Add(vehicle);
            seed.Materials.Add(material);
            seed.ServiceOrders.Add(orderA);
            seed.ServiceOrders.Add(orderB);
            seed.ServiceOrderMaterials.Add(ServiceOrderMaterial.Create(orderA.Id, material.Id, 6, 2.50m));
            seed.ServiceOrderMaterials.Add(ServiceOrderMaterial.Create(orderB.Id, material.Id, 6, 2.50m));
            await seed.SaveChangesAsync();
        }

        // Os dois pedidos leem o saldo antes de qualquer um gravar. Sem isso, o teste
        // poderia passar sem exercitar a corrida.
        var gate = new ReadGate(parties: 2);

        var results = await Task.WhenAll(
            DebitAsync(orderA.Id, gate),
            DebitAsync(orderB.Id, gate));

        results.Count(succeeded => succeeded).ShouldBe(1, "apenas uma das baixas cabe no saldo de 10 unidades");

        await using var check = CreateContext();
        var stored = await check.Materials.AsNoTracking().SingleAsync(m => m.Id == material.Id);
        stored.StockQuantity.ShouldBe(4);

        var transactions = await check.MaterialTransactions.CountAsync(t => t.MaterialId == material.Id);
        transactions.ShouldBe(1);
    }

    private async Task<bool> DebitAsync(Guid serviceOrderId, ReadGate gate)
    {
        await using var context = CreateContext();

        var order = await context.ServiceOrders.AsNoTracking().SingleAsync(o => o.Id == serviceOrderId);

        var materialReads = new GatedMaterialReadRepository(new MaterialRepository(context), gate);
        var materialWrites = new MaterialRepository(context);
        var stockDebit = new ServiceOrderStockDebit(
            new ServiceOrderMaterialRepository(context),
            materialReads,
            materialWrites,
            new MaterialTransactionRepository(context));

        try
        {
            await stockDebit.DebitActiveMaterialsAsync(order, CancellationToken.None);
            await new WorkUnit(context).Commit();
            return true;
        }
        catch (ConflictDomainException)
        {
            return false;
        }
    }

    private AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(_connectionString)
            .Options;

        return new AppDbContext(options);
    }

    // Libera todas as leituras só quando a quantidade combinada de leituras chegar.
    private sealed class ReadGate(int parties)
    {
        private int _arrived;
        private readonly TaskCompletionSource _open = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public Task ArriveAsync()
        {
            if (Interlocked.Increment(ref _arrived) >= parties)
            {
                _open.TrySetResult();
            }

            return _open.Task;
        }
    }

    private sealed class GatedMaterialReadRepository(IMaterialReadOnlyRepository inner, ReadGate gate)
        : IMaterialReadOnlyRepository
    {
        public Task<bool> ExistsByName(string name, CancellationToken cancellationToken) =>
            inner.ExistsByName(name, cancellationToken);

        public Task<bool> ExistsByNameExcludingId(string name, Guid id, CancellationToken cancellationToken) =>
            inner.ExistsByNameExcludingId(name, id, cancellationToken);

        public Task<IReadOnlyList<Material>> GetByStatus(EntityStatus status, CancellationToken cancellationToken) =>
            inner.GetByStatus(status, cancellationToken);

        public Task<IReadOnlyList<Material>> GetLowStockByStatus(EntityStatus status, CancellationToken cancellationToken) =>
            inner.GetLowStockByStatus(status, cancellationToken);

        public async Task<Material?> GetById(Guid id, CancellationToken cancellationToken)
        {
            var material = await inner.GetById(id, cancellationToken);
            await gate.ArriveAsync();
            return material;
        }
    }
}
