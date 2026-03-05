using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using System.Data;
using utmmarket.Infrastructure.Models.Data;

namespace utmmarket.Infrastructure.Data;

/// <summary>
/// FactorÃ­a de conexiones para SQL Server utilizando Microsoft.Data.SqlClient.
/// Aplica los estÃ¡ndares de seguridad y rendimiento de .NET 10.
/// </summary>
public sealed class SqlConnectionFactory(IOptions<DatabaseOptions> options) : IDbConnectionFactory
{
    private string? _connectionString;

    /// <summary>
    /// Cadena de conexiÃ³n validada mediante el uso de la propiedad field (C# 14).
    /// </summary>
    public string ConnectionString 
    { 
        get => _connectionString ??= options.Value.DefaultConnection;
        private set => _connectionString = !string.IsNullOrWhiteSpace(value) && value.Length > 20
            ? value
            : throw new ArgumentException("La cadena de conexiÃ³n es invÃ¡lida o demasiado corta.");
    }

    /// <summary>
    /// Crea e inicializa una conexiÃ³n de forma asÃ­ncrona.
    /// </summary>
    public async Task<IDbConnection> CreateConnectionAsync()
    {
        var connection = new SqlConnection(ConnectionString);
        await connection.OpenAsync();
        return connection;
    }

    /// <summary>
    /// Crea e inicializa una conexiÃ³n sÃ­ncrona.
    /// </summary>
    public IDbConnection CreateConnection() => new SqlConnection(ConnectionString);
}
