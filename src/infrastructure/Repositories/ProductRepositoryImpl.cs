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
/// Implementación concreta del repositorio de productos para SQL Server.
/// Totalmente compatible con Native AOT mediante el uso de mapeo manual (Zero Reflection).
/// </summary>
public sealed class ProductRepositoryImpl(IDbConnectionFactory connectionFactory) : IProductRepository
{
    private readonly IDbConnectionFactory _connectionFactory = connectionFactory;

    /// <summary>
    /// Recupera todos los productos mediante streaming asíncrono.
    /// </summary>
    public async IAsyncEnumerable<Product> GetAllAsync([EnumeratorCancellation] CancellationToken ct = default)
    {
        using var connection = (SqlConnection)_connectionFactory.CreateConnection();
        await connection.OpenAsync(ct);

        const string sql = "SELECT ProductoID, Nombre, SKU, Marca, Precio, Stock FROM Producto";
        using var command = new SqlCommand(sql, connection);
        using var reader = await command.ExecuteReaderAsync(ct);

        while (await reader.ReadAsync(ct))
        {
            yield return MapToEntity(reader).ToDomain();
        }
    }

    /// <summary>
    /// Busca un producto por su ID.
    /// </summary>
    public async Task<Product?> GetByIdAsync(int productId, CancellationToken ct = default)
    {
        using var connection = (SqlConnection)_connectionFactory.CreateConnection();
        await connection.OpenAsync(ct);

        const string sql = "SELECT ProductoID, Nombre, SKU, Marca, Precio, Stock FROM Producto WHERE ProductoID = @id";
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", productId);

        using var reader = await command.ExecuteReaderAsync(ct);
        if (await reader.ReadAsync(ct))
        {
            return MapToEntity(reader).ToDomain();
        }

        return null;
    }

    /// <summary>
    /// Busca un producto por su código SKU.
    /// </summary>
    public async Task<Product?> GetBySkuAsync(string sku, CancellationToken ct = default)
    {
        using var connection = (SqlConnection)_connectionFactory.CreateConnection();
        await connection.OpenAsync(ct);

        const string sql = "SELECT ProductoID, Nombre, SKU, Marca, Precio, Stock FROM Producto WHERE SKU = @sku";
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@sku", sku);

        using var reader = await command.ExecuteReaderAsync(ct);
        if (await reader.ReadAsync(ct))
        {
            return MapToEntity(reader).ToDomain();
        }

        return null;
    }

    /// <summary>
    /// Realiza una búsqueda filtrada de productos.
    /// </summary>
    public async Task<IEnumerable<Product>> FindAsync(ProductFilter filter, CancellationToken ct = default)
    {
        using var connection = (SqlConnection)_connectionFactory.CreateConnection();
        await connection.OpenAsync(ct);

        var sql = "SELECT ProductoID, Nombre, SKU, Marca, Precio, Stock FROM Producto WHERE 1=1";
        using var command = new SqlCommand();
        command.Connection = connection;

        if (!string.IsNullOrWhiteSpace(filter.Name))
        {
            sql += " AND Nombre LIKE @name";
            command.Parameters.AddWithValue("@name", $"%{filter.Name}%");
        }
        if (!string.IsNullOrWhiteSpace(filter.SKU))
        {
            sql += " AND SKU = @sku";
            command.Parameters.AddWithValue("@sku", filter.SKU);
        }
        if (filter.MinPrice.HasValue)
        {
            sql += " AND Precio >= @minPrice";
            command.Parameters.AddWithValue("@minPrice", filter.MinPrice.Value);
        }
        if (filter.MaxStock.HasValue)
        {
            sql += " AND Stock <= @maxStock";
            command.Parameters.AddWithValue("@maxStock", filter.MaxStock.Value);
        }

        command.CommandText = sql;
        var products = new List<Product>();
        using var reader = await command.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
        {
            products.Add(MapToEntity(reader).ToDomain());
        }

        return products;
    }

    /// <summary>
    /// Inserta un nuevo producto.
    /// </summary>
    public async Task<int> AddAsync(Product product, CancellationToken ct = default)
    {
        using var connection = (SqlConnection)_connectionFactory.CreateConnection();
        await connection.OpenAsync(ct);

        const string sql = @"
            INSERT INTO Producto (Nombre, SKU, Marca, Precio, Stock) 
            VALUES (@nombre, @sku, @marca, @precio, @stock);
            SELECT SCOPE_IDENTITY();";

        using var command = new SqlCommand(sql, connection);
        var entity = product.ToEntity();
        
        command.Parameters.AddWithValue("@nombre", entity.Nombre);
        command.Parameters.AddWithValue("@sku", entity.SKU);
        command.Parameters.AddWithValue("@marca", (object?)entity.Marca ?? DBNull.Value);
        command.Parameters.AddWithValue("@precio", entity.Precio);
        command.Parameters.AddWithValue("@stock", entity.Stock);

        var result = await command.ExecuteScalarAsync(ct);
        return Convert.ToInt32(result);
    }

    /// <summary>
    /// Actualiza un producto existente.
    /// </summary>
    public async Task UpdateAsync(Product product, CancellationToken ct = default)
    {
        using var connection = (SqlConnection)_connectionFactory.CreateConnection();
        await connection.OpenAsync(ct);

        const string sql = @"
            UPDATE Producto SET 
                Nombre = @nombre, 
                Marca = @marca, 
                Precio = @precio, 
                Stock = @stock 
            WHERE ProductoID = @id";

        using var command = new SqlCommand(sql, connection);
        var entity = product.ToEntity();

        command.Parameters.AddWithValue("@id", entity.ProductoID);
        command.Parameters.AddWithValue("@nombre", entity.Nombre);
        command.Parameters.AddWithValue("@marca", (object?)entity.Marca ?? DBNull.Value);
        command.Parameters.AddWithValue("@precio", entity.Precio);
        command.Parameters.AddWithValue("@stock", entity.Stock);

        await command.ExecuteNonQueryAsync(ct);
    }

    /// <summary>
    /// Actualiza el stock de forma atómica.
    /// </summary>
    public async Task UpdateStockAsync(int productId, int newStock, CancellationToken ct = default)
    {
        using var connection = (SqlConnection)_connectionFactory.CreateConnection();
        await connection.OpenAsync(ct);

        const string sql = "UPDATE Producto SET Stock = @stock WHERE ProductoID = @id";
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", productId);
        command.Parameters.AddWithValue("@stock", newStock);

        await command.ExecuteNonQueryAsync(ct);
    }

    /// <summary>
    /// Elimina un producto.
    /// </summary>
    public async Task<bool> DeleteAsync(int productId, CancellationToken ct = default)
    {
        using var connection = (SqlConnection)_connectionFactory.CreateConnection();
        await connection.OpenAsync(ct);

        const string sql = "DELETE FROM Producto WHERE ProductoID = @id";
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", productId);

        var rows = await command.ExecuteNonQueryAsync(ct);
        return rows > 0;
    }

    /// <summary>
    /// Mapeo manual de SqlDataReader a ProductoEntity.
    /// Crucial para evitar reflexión en Native AOT.
    /// </summary>
    private static ProductoEntity MapToEntity(SqlDataReader reader)
    {
        return new ProductoEntity(
            productoId: reader.GetInt32(reader.GetOrdinal("ProductoID")),
            sku: reader.GetString(reader.GetOrdinal("SKU"))
        )
        {
            Nombre = reader.GetString(reader.GetOrdinal("Nombre")),
            Marca = reader.IsDBNull(reader.GetOrdinal("Marca")) ? null : reader.GetString(reader.GetOrdinal("Marca")),
            Precio = reader.GetDecimal(reader.GetOrdinal("Precio")),
            Stock = reader.GetInt32(reader.GetOrdinal("Stock"))
        };
    }
}
