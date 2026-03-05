using System.Data;

namespace utmmarket.Infrastructure.Data;

/// <summary>
/// Contrato para la creaciÃ³n de conexiones seguras a SQL Server.
/// </summary>
public interface IDbConnectionFactory
{
    /// <summary>
    /// Crea y abre una nueva conexiÃ³n asÃ­ncrona.
    /// </summary>
    Task<IDbConnection> CreateConnectionAsync();

    /// <summary>
    /// Crea una nueva conexiÃ³n sÃ­ncrona.
    /// </summary>
    IDbConnection CreateConnection();
}
