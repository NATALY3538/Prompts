using System.Data;
using System.Runtime.CompilerServices;
using Microsoft.Data.SqlClient;
using utmmarket.Core.Entities;
using utmmarket.Core.Repositories;
using utmmarket.Infrastructure.Data;
using utmmarket.Infrastructure.Mappers;
using utmmarket.Infrastructure.Models.Data;

namespace utmmarket.Infrastructure.Repositories;

/// <summary>
/// ImplementaciÃ³n concreta del repositorio de Clientes optimizada para Native AOT.
/// </summary>
public sealed class ClientRepositoryImpl(IDbConnectionFactory connectionFactory) : IClienteRepository
{
    private const string TableName = "[dbo].[cliente]";

    public async IAsyncEnumerable<Client> GetAllAsync([EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        using var connection = await connectionFactory.CreateConnectionAsync();
        using var command = new SqlCommand($"SELECT CustomerID, FullName, Email, IsActive FROM {TableName}", (SqlConnection)connection);
        
        using var reader = await command.ExecuteReaderAsync(cancellationToken);
        
        while (await reader.ReadAsync(cancellationToken))
        {
            yield return MapToEntity(reader).ToDomain();
        }
    }

    public async Task<Client?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        using var connection = await connectionFactory.CreateConnectionAsync();
        using var command = new SqlCommand($"SELECT CustomerID, FullName, Email, IsActive FROM {TableName} WHERE CustomerID = @id", (SqlConnection)connection);
        command.Parameters.AddWithValue("@id", id);

        using var reader = await command.ExecuteReaderAsync(cancellationToken);
        
        if (await reader.ReadAsync(cancellationToken))
        {
            return MapToEntity(reader).ToDomain();
        }

        return null;
    }

    public async Task<IEnumerable<Client>> FindAsync(ClienteFilter filter, CancellationToken cancellationToken = default)
    {
        var clients = new List<Client>();
        using var connection = await connectionFactory.CreateConnectionAsync();
        
        var query = $"SELECT CustomerID, FullName, Email, IsActive FROM {TableName} WHERE 1=1";
        using var command = new SqlCommand();
        command.Connection = (SqlConnection)connection;

        if (!string.IsNullOrWhiteSpace(filter.FullName))
        {
            query += " AND FullName LIKE @fullName";
            command.Parameters.AddWithValue("@fullName", $"%{filter.FullName}%");
        }

        if (!string.IsNullOrWhiteSpace(filter.Email))
        {
            query += " AND Email LIKE @email";
            command.Parameters.AddWithValue("@email", $"%{filter.Email}%");
        }

        if (filter.IsActive.HasValue)
        {
            query += " AND IsActive = @isActive";
            command.Parameters.AddWithValue("@isActive", filter.IsActive.Value);
        }

        command.CommandText = query;

        using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            clients.Add(MapToEntity(reader).ToDomain());
        }

        return clients;
    }

    public async Task<Client> AddAsync(Client client, CancellationToken cancellationToken = default)
    {
        using var connection = await connectionFactory.CreateConnectionAsync();
        var sql = $@"INSERT INTO {TableName} (FullName, Email, IsActive) 
                     OUTPUT INSERTED.CustomerID
                     VALUES (@fullName, @email, @isActive)";
        
        using var command = new SqlCommand(sql, (SqlConnection)connection);
        command.Parameters.AddWithValue("@fullName", client.FullName);
        command.Parameters.AddWithValue("@email", client.Email);
        command.Parameters.AddWithValue("@isActive", client.IsActive);

        var id = (int)await command.ExecuteScalarAsync(cancellationToken);
        
        return new Client(id, client.FullName, client.Email, client.IsActive);
    }

    public async Task UpdateAsync(Client client, CancellationToken cancellationToken = default)
    {
        using var connection = await connectionFactory.CreateConnectionAsync();
        var sql = $"UPDATE {TableName} SET FullName = @fullName, Email = @email, IsActive = @isActive WHERE CustomerID = @id";
        
        using var command = new SqlCommand(sql, (SqlConnection)connection);
        command.Parameters.AddWithValue("@id", client.ClientID);
        command.Parameters.AddWithValue("@fullName", client.FullName);
        command.Parameters.AddWithValue("@email", client.Email);
        command.Parameters.AddWithValue("@isActive", client.IsActive);

        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private static ClienteEntity MapToEntity(SqlDataReader reader)
    {
        var entity = new ClienteEntity(reader.GetInt32(0))
        {
            FullName = reader.GetString(1),
            Email = reader.GetString(2),
            IsActive = reader.GetBoolean(3)
        };
        return entity;
    }
}
