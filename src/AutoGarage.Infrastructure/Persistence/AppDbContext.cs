using AutoGarage.Application.Outbox.Models;
using AutoGarage.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AutoGarage.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Employee> Employees { get; set; }

    public DbSet<Customer> Customers { get; set; }

    public DbSet<Vehicle> Vehicles { get; set; }

    public DbSet<Service> Services { get; set; }

    public DbSet<Material> Materials { get; set; }

    public DbSet<MaterialTransaction> MaterialTransactions { get; set; }

    public DbSet<ServiceOrder> ServiceOrders { get; set; }

    public DbSet<ServiceOrderService> ServiceOrderServices { get; set; }

    public DbSet<ServiceOrderMaterial> ServiceOrderMaterials { get; set; }

    public DbSet<ServiceOrderStatusHistory> ServiceOrderStatusHistories { get; set; }

    public DbSet<OutboxMessage> OutboxMessages { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
