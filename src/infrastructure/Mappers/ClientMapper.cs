using utmmarket.Core.Entities;
using utmmarket.Infrastructure.Models.Data;

namespace utmmarket.Infrastructure.Mappers;

/// <summary>
/// Proporciona mÃ©todos de extensiÃ³n estÃ¡ticos para la transformaciÃ³n bidireccional entre 
/// las entidades de dominio (Client) y las entidades de infraestructura (ClienteEntity).
/// Optimizados para Native AOT y alto rendimiento en .NET 10.
/// </summary>
public static class ClientMapper
{
    /// <summary>
    /// Convierte una entidad de base de datos a un objeto de dominio.
    /// </summary>
    /// <param name="entity">Entidad de persistencia 'ClienteEntity'.</param>
    /// <returns>Objeto de negocio 'Client'.</returns>
    public static Client ToDomain(this ClienteEntity entity)
    {
        if (entity is null) return null!;

        return new Client(
            entity.CustomerID,
            entity.FullName,
            entity.Email,
            entity.IsActive
        );
    }

    /// <summary>
    /// Convierte un objeto de dominio a una entidad de base de datos.
    /// </summary>
    /// <param name="client">Objeto de negocio 'Client'.</param>
    /// <returns>Entidad de persistencia 'ClienteEntity'.</returns>
    public static ClienteEntity ToEntity(this Client client)
    {
        if (client is null) return null!;

        return new ClienteEntity(client.ClientID)
        {
            FullName = client.FullName,
            Email = client.Email,
            IsActive = client.IsActive
        };
    }
}
