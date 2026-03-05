using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using utmmarket.Infrastructure.Data;
using utmmarket.Infrastructure.Models.Data;
using utmmarket.Core.Repositories;
using utmmarket.Infrastructure.Repositories;
using Microsoft.Extensions.Configuration;

namespace utmmarket.Infrastructure;

/// <summary>
/// Extensiones para el registro de servicios de infraestructura.
/// </summary>
public static class InfrastructureExtensions
{
    /// <summary>
    /// Configura y registra los servicios de persistencia y datos.
    /// </summary>
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
    {
        // Enlace directo a la sección de configuración
        services.AddOptions<DatabaseOptions>()
            .BindConfiguration(DatabaseOptions.SectionName)
            .ValidateOnStart();

        services.AddSingleton<IValidateOptions<DatabaseOptions>, DatabaseOptionsValidator>();

        // Registro de FactorÃ­a de Conexiones
        services.AddSingleton<IDbConnectionFactory, SqlConnectionFactory>();
        
        // Registro de Repositorios (Scoped para manejo de transacciones si fuera necesario)
        services.AddScoped<IProductRepository, ProductRepositoryImpl>();
        services.AddScoped<ISaleRepository, SaleRepositoryImpl>();
        services.AddScoped<IClienteRepository, ClientRepositoryImpl>();

        return services;    }
}
