using Microsoft.Extensions.DependencyInjection;
using utmmarket.Core.UseCases;

namespace utmmarket.Application;

/// <summary>
/// Registro de servicios de aplicación.
/// </summary>
public static class ApplicationExtensions
{
    /// <summary>
    /// Registra todos los casos de uso de la aplicación.
    /// </summary>
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        // Product Use Cases
        services.AddScoped<ICreateProductUseCase, CreateProductUseCaseImpl>();
        services.AddScoped<IFindProductsUseCase, FindProductsUseCaseImpl>();
        services.AddScoped<IGetAllProductsUseCase, GetAllProductsUseCaseImpl>();
        services.AddScoped<IGetProductByIdUseCase, GetProductByIdUseCaseImpl>();
        services.AddScoped<IUpdateProductStockUseCase, UpdateProductStockUseCaseImpl>();
        services.AddScoped<IUpdateProductUseCase, UpdateProductUseCaseImpl>();
        services.AddScoped<ILowStockAlertUseCase, LowStockAlertUseCaseImpl>();

        // Sale Use Cases
        services.AddScoped<ICreateSaleUseCase, CreateSaleUseCaseImpl>();
        services.AddScoped<IFetchAllSalesUseCase, FetchAllSalesUseCaseImpl>();
        services.AddScoped<IFetchSaleByIdUseCase, FetchSaleByIdUseCaseImpl>();
        services.AddScoped<IFetchSalesByFilterUseCase, FetchSalesByFilterUseCaseImpl>();
        services.AddScoped<IUpdateSaleStatusUseCase, UpdateSaleStatusUseCaseImpl>();

        // Client Use Cases
        services.AddScoped<IGetAllClientsUseCase, GetAllClientsUseCaseImpl>();
        services.AddScoped<IGetClientByIdUseCase, GetClientByIdUseCaseImpl>();
        services.AddScoped<ICreateClientUseCase, CreateClientUseCaseImpl>();

        return services;
    }
}
