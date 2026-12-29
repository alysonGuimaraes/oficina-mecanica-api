using AutoGarage.Domain.Repositories;
using AutoGarage.Domain.Repositories.Customers;
using AutoGarage.Domain.Repositories.Vehicles;
using AutoGarage.Application.Outbox.Interfaces;
using AutoGarage.Application.Services.Authentication;
using AutoGarage.Domain.Repositories.Employees;
using AutoGarage.Domain.Repositories.Services;
using AutoGarage.Domain.Repositories.Materials;
using AutoGarage.Domain.Repositories.MaterialTransactions;
using AutoGarage.Domain.Repositories.ServiceOrders.ServiceOrders;
using AutoGarage.Domain.Repositories.ServiceOrders.ServiceOrderServices;
using AutoGarage.Domain.Repositories.ServiceOrders.ServiceOrderMaterials;
using AutoGarage.Domain.Repositories.ServiceOrders.ServiceOrderStatusHistories;
using AutoGarage.Infrastructure.Authentication;
using AutoGarage.Infrastructure.Persistence;
using AutoGarage.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AutoGarage.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {

        AddAuthentication(services, configuration);


        AddRepositories(services);

        AddDbContext(services, configuration);

        return services;
    }

    private static void AddAuthentication(IServiceCollection services, IConfiguration configuration)
    {
        var auth = configuration.GetSection("Settings:Auth").Get<AuthSettings>() ?? new AuthSettings();
        var settings = auth.ForEmployees();

        if (string.IsNullOrWhiteSpace(settings.Key))
        {
            throw new InvalidOperationException("Settings:Auth:EmployeeKey must be configured.");
        }

        services.AddSingleton<IAccessTokenGenerator>(new JwtAccessTokenGenerator(settings));
    }

    private static void AddDbContext(IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        services.AddDbContext<AppDbContext>(dbContextOptions =>
        {
            dbContextOptions.UseNpgsql(connectionString);
        });
    }

    private static void AddRepositories(IServiceCollection services)
    {
        services.AddScoped<IUnitWork, WorkUnit>();

        services.AddScoped<IEmployeeWriteOnlyRepository, EmployeeRepository>();
        services.AddScoped<IEmployeeReadOnlyRepository, EmployeeRepository>();

        services.AddScoped<IOutboxWriter, OutboxWriter>();

        services.AddScoped<ICustomerWriteOnlyRepository, CustomerRepository>();
        services.AddScoped<ICustomerReadOnlyRepository, CustomerRepository>();
        services.AddScoped<IVehicleWriteOnlyRepository, VehicleRepository>();
        services.AddScoped<IVehicleReadOnlyRepository, VehicleRepository>();

        services.AddScoped<IServiceWriteOnlyRepository, ServiceRepository>();
        services.AddScoped<IServiceReadOnlyRepository, ServiceRepository>();

        services.AddScoped<IMaterialWriteOnlyRepository, MaterialRepository>();
        services.AddScoped<IMaterialReadOnlyRepository, MaterialRepository>();
        services.AddScoped<IMaterialTransactionWriteOnlyRepository, MaterialTransactionRepository>();
        services.AddScoped<IMaterialTransactionReadOnlyRepository, MaterialTransactionRepository>();

        services.AddScoped<IServiceOrderReadOnlyRepository, ServiceOrderRepository>();
        services.AddScoped<IServiceOrderWriteOnlyRepository, ServiceOrderRepository>();
        services.AddScoped<IServiceOrderServiceReadOnlyRepository, ServiceOrderServiceRepository>();
        services.AddScoped<IServiceOrderServiceWriteOnlyRepository, ServiceOrderServiceRepository>();
        services.AddScoped<IServiceOrderMaterialReadOnlyRepository, ServiceOrderMaterialRepository>();
        services.AddScoped<IServiceOrderMaterialWriteOnlyRepository, ServiceOrderMaterialRepository>();
        services.AddScoped<IServiceOrderStatusHistoryReadOnlyRepository, ServiceOrderStatusHistoryRepository>();
        services.AddScoped<IServiceOrderStatusHistoryWriteOnlyRepository, ServiceOrderStatusHistoryRepository>();
    }
}
