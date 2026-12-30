using AutoGarage.Application.Services.Cryptography;
using AutoGarage.Application.Services.ServiceOrders;
using AutoGarage.Application.Services.Notifications;
using AutoGarage.Application.Services.Normalization;
using AutoGarage.Application.UseCases.Customers.CreateCustomer;
using AutoGarage.Application.UseCases.Customers.GetCustomerByDocument;
using AutoGarage.Application.UseCases.Customers.GetCustomerById;
using AutoGarage.Application.UseCases.Customers.ListCustomers;
using AutoGarage.Application.UseCases.Customers.UpdateCustomer;
using AutoGarage.Application.UseCases.Customers.UpdateCustomerStatus;
using AutoGarage.Application.UseCases.Vehicles.CreateVehicle;
using AutoGarage.Application.UseCases.Vehicles.GetVehicleById;
using AutoGarage.Application.UseCases.Vehicles.ListVehicles;
using AutoGarage.Application.UseCases.Vehicles.TransferVehicleOwner;
using AutoGarage.Application.UseCases.Vehicles.UpdateVehicle;
using AutoGarage.Application.UseCases.Vehicles.UpdateVehicleStatus;
using AutoGarage.Application.UseCases.Auth.Login;
using AutoGarage.Application.UseCases.Employees.CreateEmployee;
using AutoGarage.Application.UseCases.Employees.GetEmployeeById;
using AutoGarage.Application.UseCases.Employees.ListEmployees;
using AutoGarage.Application.UseCases.Employees.UpdateEmployee;
using AutoGarage.Application.UseCases.Employees.UpdateEmployeeStatus;
using AutoGarage.Application.UseCases.Services.CreateService;
using AutoGarage.Application.UseCases.Services.GetServiceById;
using AutoGarage.Application.UseCases.Services.ListServices;
using AutoGarage.Application.UseCases.Services.UpdateService;
using AutoGarage.Application.UseCases.Services.UpdateServiceStatus;
using AutoGarage.Application.UseCases.Materials.CreateMaterial;
using AutoGarage.Application.UseCases.Materials.GetMaterialById;
using AutoGarage.Application.UseCases.Materials.ListLowStockMaterials;
using AutoGarage.Application.UseCases.Materials.ListMaterials;
using AutoGarage.Application.UseCases.Materials.UpdateMaterial;
using AutoGarage.Application.UseCases.Materials.UpdateMaterialStatus;
using AutoGarage.Application.UseCases.Materials.StockEntry;
using AutoGarage.Application.UseCases.Materials.StockOut;
using AutoGarage.Application.UseCases.Materials.ListMaterialTransactions;
using AutoGarage.Application.UseCases.MaterialTransactions.ListAllMaterialTransactions;
using AutoGarage.Application.UseCases.MaterialTransactions.GetMaterialTransactionById;
using AutoGarage.Application.UseCases.ServiceOrders.CreateServiceOrder;
using AutoGarage.Application.UseCases.ServiceOrders.AddMaterialToServiceOrder;
using AutoGarage.Application.UseCases.ServiceOrders.AddServiceToServiceOrder;
using AutoGarage.Application.UseCases.ServiceOrders.DeliverServiceOrder;
using AutoGarage.Application.UseCases.ServiceOrders.DiagnoseServiceOrder;
using AutoGarage.Application.UseCases.ServiceOrders.GetServiceOrderById;
using AutoGarage.Application.UseCases.ServiceOrders.RemoveMaterialFromServiceOrder;
using AutoGarage.Application.UseCases.ServiceOrders.SendServiceOrderBudget;
using AutoGarage.Application.UseCases.ServiceOrders.CancelServiceOrder;
using AutoGarage.Application.UseCases.ServiceOrders.CompleteServiceOrder;
using AutoGarage.Application.UseCases.ServiceOrders.StartServiceOrderExecution;
using AutoGarage.Application.UseCases.ServiceOrders.RemoveServiceFromServiceOrder;
using AutoGarage.Application.UseCases.ServiceOrders.ListServiceOrders;
using AutoGarage.Application.UseCases.ServiceOrders.ListCustomerServiceOrders;
using AutoGarage.Application.UseCases.ServiceOrders.CustomerServiceOrderApproval;
using Mapster;
using MapsterMapper;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using System.Reflection;

namespace AutoGarage.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services, IConfiguration configuration)
    {

        AddUseCases(services);

        AddPasswordEncripter(services, configuration);

        services.AddSingleton<IStringNormalizer, StringNormalizer>();

        AddMapsterConfig(services);

        AddServiceOrderApproval(services, configuration);
        AddNotifications(services, configuration);

        return services;
    }

    private static void AddUseCases(IServiceCollection services)
    {
        services.AddScoped<ICreateEmployeeUseCase, CreateEmployeeUseCase>();
        services.AddScoped<IListEmployeesUseCase, ListEmployeesUseCase>();
        services.AddScoped<IGetEmployeeByIdUseCase, GetEmployeeByIdUseCase>();
        services.AddScoped<IUpdateEmployeeUseCase, UpdateEmployeeUseCase>();
        services.AddScoped<IUpdateEmployeeStatusUseCase, UpdateEmployeeStatusUseCase>();
        services.AddScoped<ICreateCustomerUseCase, CreateCustomerUseCase>();
        services.AddScoped<IListCustomersUseCase, ListCustomersUseCase>();
        services.AddScoped<IGetCustomerByIdUseCase, GetCustomerByIdUseCase>();
        services.AddScoped<IGetCustomerByDocumentUseCase, GetCustomerByDocumentUseCase>();
        services.AddScoped<IUpdateCustomerUseCase, UpdateCustomerUseCase>();
        services.AddScoped<IUpdateCustomerStatusUseCase, UpdateCustomerStatusUseCase>();
        services.AddScoped<ILoginUseCase, LoginUseCase>();
        services.AddScoped<ICreateVehicleUseCase, CreateVehicleUseCase>();
        services.AddScoped<IListVehiclesUseCase, ListVehiclesUseCase>();
        services.AddScoped<IGetVehicleByIdUseCase, GetVehicleByIdUseCase>();
        services.AddScoped<IUpdateVehicleUseCase, UpdateVehicleUseCase>();
        services.AddScoped<ITransferVehicleOwnerUseCase, TransferVehicleOwnerUseCase>();
        services.AddScoped<IUpdateVehicleStatusUseCase, UpdateVehicleStatusUseCase>();
        services.AddScoped<ICreateServiceUseCase, CreateServiceUseCase>();
        services.AddScoped<IListServicesUseCase, ListServicesUseCase>();
        services.AddScoped<IGetServiceByIdUseCase, GetServiceByIdUseCase>();
        services.AddScoped<IUpdateServiceUseCase, UpdateServiceUseCase>();
        services.AddScoped<IUpdateServiceStatusUseCase, UpdateServiceStatusUseCase>();
        services.AddScoped<ICreateMaterialUseCase, CreateMaterialUseCase>();
        services.AddScoped<IListMaterialsUseCase, ListMaterialsUseCase>();
        services.AddScoped<IGetMaterialByIdUseCase, GetMaterialByIdUseCase>();
        services.AddScoped<IListLowStockMaterialsUseCase, ListLowStockMaterialsUseCase>();
        services.AddScoped<IUpdateMaterialUseCase, UpdateMaterialUseCase>();
        services.AddScoped<IUpdateMaterialStatusUseCase, UpdateMaterialStatusUseCase>();
        services.AddScoped<IStockEntryUseCase, StockEntryUseCase>();
        services.AddScoped<IStockOutUseCase, StockOutUseCase>();
        services.AddScoped<IListMaterialTransactionsUseCase, ListMaterialTransactionsUseCase>();
        services.AddScoped<IListAllMaterialTransactionsUseCase, ListAllMaterialTransactionsUseCase>();
        services.AddScoped<IGetMaterialTransactionByIdUseCase, GetMaterialTransactionByIdUseCase>();
        services.AddScoped<ICreateServiceOrderUseCase, CreateServiceOrderUseCase>();
        services.AddScoped<IListServiceOrdersUseCase, ListServiceOrdersUseCase>();
        services.AddScoped<IGetServiceOrderByIdUseCase, GetServiceOrderByIdUseCase>();
        services.AddScoped<ServiceOrderLookup>();
        services.AddScoped<IDiagnoseServiceOrderUseCase, DiagnoseServiceOrderUseCase>();
        services.AddScoped<IDeliverServiceOrderUseCase, DeliverServiceOrderUseCase>();
        services.AddScoped<IAddServiceToServiceOrderUseCase, AddServiceToServiceOrderUseCase>();
        services.AddScoped<IAddMaterialToServiceOrderUseCase, AddMaterialToServiceOrderUseCase>();
        services.AddScoped<IRemoveServiceFromServiceOrderUseCase, RemoveServiceFromServiceOrderUseCase>();
        services.AddScoped<IRemoveMaterialFromServiceOrderUseCase, RemoveMaterialFromServiceOrderUseCase>();
        services.AddScoped<ISendServiceOrderBudgetUseCase, SendServiceOrderBudgetUseCase>();
        services.AddScoped<ServiceOrderStockDebit>();
        services.AddScoped<ServiceOrderStockReturn>();
        services.AddScoped<IStartServiceOrderExecutionUseCase, StartServiceOrderExecutionUseCase>();
        services.AddScoped<ICompleteServiceOrderUseCase, CompleteServiceOrderUseCase>();
        services.AddScoped<ICancelServiceOrderUseCase, CancelServiceOrderUseCase>();
        services.AddScoped<IListCustomerServiceOrdersUseCase, ListCustomerServiceOrdersUseCase>();
        services.AddScoped<ICustomerServiceOrderApprovalUseCase, CustomerServiceOrderApprovalUseCase>();
        services.AddScoped<IServiceOrderStatusNotifier, ServiceOrderStatusNotifier>();
    }

    // Ausente ou inválido vira desligado: o padrão é não enviar nada, e a ligação é uma decisão explícita.
    private static void AddNotifications(IServiceCollection services, IConfiguration configuration)
    {
        var enabled = bool.TryParse(configuration["Settings:Notifications:Enabled"], out var value) && value;

        services.AddSingleton(new NotificationSettings(enabled));
    }

    private static void AddServiceOrderApproval(IServiceCollection services, IConfiguration configuration)
    {
        var raw = configuration["Settings:ServiceOrders:ApprovalDeadlineDays"];

        if (!int.TryParse(raw, out var deadlineDays) || deadlineDays <= 0)
        {
            throw new InvalidOperationException("Settings:ServiceOrders:ApprovalDeadlineDays must be a positive integer.");
        }

        services.AddSingleton(new ServiceOrderApprovalSettings(deadlineDays));
        services.TryAddSingleton(TimeProvider.System);
    }

    private static void AddPasswordEncripter(IServiceCollection services, IConfiguration configuration)
    {
        var additionalKey = configuration["Settings:Password:AdditionalKey"];
        services.AddScoped(option => new PasswordEncripter(additionalKey!));
    }

    private static void AddMapsterConfig(IServiceCollection services)
    {
        var mapsterConfig = TypeAdapterConfig.GlobalSettings;
        mapsterConfig.Scan(Assembly.GetExecutingAssembly());

        services.AddSingleton(mapsterConfig);
        services.AddScoped<IMapper, ServiceMapper>();
    }
}
