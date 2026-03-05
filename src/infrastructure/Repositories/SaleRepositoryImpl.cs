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
/// ImplementaciÃ³n de alto rendimiento del repositorio de ventas para SQL Server.
/// </summary>
public sealed class SaleRepositoryImpl(IDbConnectionFactory connectionFactory, IProductRepository productRepository) : ISaleRepository  
{
    private readonly IDbConnectionFactory _connectionFactory = connectionFactory;
    private readonly IProductRepository _productRepository = productRepository;

    public async IAsyncEnumerable<Sale> GetAllAsync([EnumeratorCancellation] CancellationToken ct = default)
    {
        using var connection = (SqlConnection)await _connectionFactory.CreateConnectionAsync();

        const string sql = @"
            SELECT
                v.VentaID, v.Folio, v.FechaVenta, v.TotalArticulos, v.TotalVenta, v.Estatus,
                d.DetalleID, d.VentaID as DetalleVentaID, d.ProductoID, d.PrecioUnitario, d.Cantidad, d.TotalDetalle,
                d.FechaInicioRegistro, d.FechaFinalRegistro,
                p.Nombre, p.SKU, p.Marca, p.Precio as CurrentProductPrice, p.Stock
            FROM Venta v
            LEFT JOIN DetalleVenta d ON v.VentaID = d.VentaID
            LEFT JOIN Producto p ON d.ProductoID = p.ProductoID
            ORDER BY v.VentaID";

        using var command = new SqlCommand(sql, connection);
        using var reader = await command.ExecuteReaderAsync(ct);

        VentaEntity? currentVenta = null;
        var details = new List<(DetalleVentaEntity Entity, Product Product)>();

        while (await reader.ReadAsync(ct))
        {
            int ventaId = reader.GetInt32(reader.GetOrdinal("VentaID"));

            if (currentVenta != null && currentVenta.VentaID != ventaId)
            {
                yield return BuildSale(currentVenta, details);
                details.Clear();
            }

            if (currentVenta == null || currentVenta.VentaID != ventaId)
            {
                currentVenta = MapVenta(reader);
            }

            if (!reader.IsDBNull(reader.GetOrdinal("DetalleID")))
            {
                var detailEntity = MapDetalle(reader);
                var product = MapProduct(reader);
                details.Add((detailEntity, product));
            }
        }

        if (currentVenta != null)
        {
            yield return BuildSale(currentVenta, details);
        }
    }

    public async Task<Sale?> GetByIdAsync(int saleId, CancellationToken ct = default)
    {
        using var connection = (SqlConnection)await _connectionFactory.CreateConnectionAsync();

        const string sql = @"
            SELECT VentaID, Folio, FechaVenta, TotalArticulos, TotalVenta, Estatus FROM Venta WHERE VentaID = @id;
            SELECT d.DetalleID, d.VentaID, d.ProductoID, d.PrecioUnitario, d.Cantidad, d.TotalDetalle,
                   d.FechaInicioRegistro, d.FechaFinalRegistro,
                   p.Nombre, p.SKU, p.Marca, p.Precio as CurrentProductPrice, p.Stock
            FROM DetalleVenta d
            JOIN Producto p ON d.ProductoID = p.ProductoID
            WHERE d.VentaID = @id";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", saleId);

        using var reader = await command.ExecuteReaderAsync(ct);

        if (!await reader.ReadAsync(ct)) return null;
        var ventaEntity = MapVenta(reader);

        await reader.NextResultAsync(ct);
        var details = new List<(DetalleVentaEntity Entity, Product Product)>();
        while (await reader.ReadAsync(ct))
        {
            details.Add((MapDetalle(reader), MapProduct(reader)));
        }

        return BuildSale(ventaEntity, details);
    }

    public async Task<Sale?> GetByFolioAsync(string folio, CancellationToken ct = default)
    {
        using var connection = (SqlConnection)await _connectionFactory.CreateConnectionAsync();

        const string sql = "SELECT VentaID FROM Venta WHERE Folio = @folio";
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@folio", folio);

        var id = await command.ExecuteScalarAsync(ct);
        return id != null ? await GetByIdAsync((int)id, ct) : null;
    }

    public async Task<IEnumerable<Sale>> FindAsync(SaleFilter filter, CancellationToken ct = default)
    {
        using var connection = (SqlConnection)await _connectionFactory.CreateConnectionAsync();
        if (connection.State != ConnectionState.Open) await connection.OpenAsync(ct);
        
        var sql = new System.Text.StringBuilder(@"
            SELECT DISTINCT v.VentaID FROM Venta v
            LEFT JOIN DetalleVenta d ON v.VentaID = d.VentaID
            WHERE 1=1 ");

        var parameters = new List<SqlParameter>();

        if (!string.IsNullOrEmpty(filter.Folio))
        {
            sql.Append(" AND v.Folio LIKE @folio");
            parameters.Add(new SqlParameter("@folio", $"%{filter.Folio}%"));
        }

        if (filter.Status.HasValue)
        {
            sql.Append(" AND v.Estatus = @status");
            parameters.Add(new SqlParameter("@status", (byte)filter.Status.Value));
        }

        // Filtro por Fecha de Venta (Cabecera)
        if (filter.StartDate.HasValue)
        {
            sql.Append(" AND v.FechaVenta >= @start");
            parameters.Add(new SqlParameter("@start", filter.StartDate.Value.Date));
        }

        if (filter.EndDate.HasValue)
        {
            // Hasta el final del día seleccionado
            sql.Append(" AND v.FechaVenta < @endPlusOne");
            parameters.Add(new SqlParameter("@endPlusOne", filter.EndDate.Value.Date.AddDays(1)));
        }

        // Filtro por Fechas de Registro en DetalleVenta
        if (filter.RegistrationStartDate.HasValue)
        {
            sql.Append(" AND (d.FechaInicioRegistro IS NOT NULL AND d.FechaInicioRegistro >= @regStart)");
            parameters.Add(new SqlParameter("@regStart", filter.RegistrationStartDate.Value.Date));
        }

        if (filter.RegistrationEndDate.HasValue)
        {
            sql.Append(" AND (d.FechaFinalRegistro IS NOT NULL AND d.FechaFinalRegistro <= @regEnd)");
            parameters.Add(new SqlParameter("@regEnd", filter.RegistrationEndDate.Value.Date));
        }

        var saleIds = new List<int>();
        using (var command = new SqlCommand(sql.ToString(), connection))
        {
            command.Parameters.AddRange([.. parameters]);
            using var reader = await command.ExecuteReaderAsync(ct);
            while (await reader.ReadAsync(ct))
            {
                saleIds.Add(reader.GetInt32(0));
            }
        }

        var results = new List<Sale>();
        foreach (var id in saleIds)
        {
            var sale = await GetByIdAsync(id, ct);
            if (sale != null) results.Add(sale);
        }

        return results;
    }

    public async Task<Sale> AddAsync(Sale sale, CancellationToken ct = default)
    {
        using var connection = (SqlConnection)await _connectionFactory.CreateConnectionAsync();
        using var transaction = connection.BeginTransaction();

        try
        {
            const string sqlVenta = @"
                INSERT INTO Venta (Folio, FechaVenta, TotalArticulos, TotalVenta, Estatus)
                VALUES (@folio, @fecha, @articulos, @total, @estatus);
                SELECT SCOPE_IDENTITY();";

            using var cmdVenta = new SqlCommand(sqlVenta, connection, transaction);
            var entity = sale.ToEntity();
            cmdVenta.Parameters.AddWithValue("@folio", entity.Folio);
            cmdVenta.Parameters.AddWithValue("@fecha", entity.FechaVenta);
            cmdVenta.Parameters.AddWithValue("@articulos", entity.TotalArticulos);
            cmdVenta.Parameters.AddWithValue("@total", entity.TotalVenta);
            cmdVenta.Parameters.AddWithValue("@estatus", entity.Estatus);

            var saleId = Convert.ToInt32(await cmdVenta.ExecuteScalarAsync(ct));

            foreach (var detail in sale.Details)
            {
                const string sqlDetail = @"
                    INSERT INTO DetalleVenta (VentaID, ProductoID, PrecioUnitario, Cantidad, TotalDetalle, FechaInicioRegistro, FechaFinalRegistro)
                    VALUES (@ventaId, @prodId, @precio, @cantidad, @total, @fechaInicio, @fechaFinal);";

                using var cmdDetail = new SqlCommand(sqlDetail, connection, transaction);
                cmdDetail.Parameters.AddWithValue("@ventaId", saleId);
                cmdDetail.Parameters.AddWithValue("@prodId", detail.Product.ProductID);
                cmdDetail.Parameters.AddWithValue("@precio", detail.UnitPrice);
                cmdDetail.Parameters.AddWithValue("@cantidad", detail.Quantity);
                cmdDetail.Parameters.AddWithValue("@total", detail.TotalDetail);
                cmdDetail.Parameters.AddWithValue("@fechaInicio", (object?)detail.FechaInicioRegistro ?? DBNull.Value);
                cmdDetail.Parameters.AddWithValue("@fechaFinal", (object?)detail.FechaFinalRegistro ?? DBNull.Value);
                await cmdDetail.ExecuteNonQueryAsync(ct);
            }

            await transaction.CommitAsync(ct);
            return (await GetByIdAsync(saleId, ct))!;
        }
        catch
        {
            await transaction.RollbackAsync(ct);
            throw;
        }
    }

    public async Task UpdateAsync(Sale sale, CancellationToken ct = default)
    {
        using var connection = (SqlConnection)await _connectionFactory.CreateConnectionAsync();
        const string sql = "UPDATE Venta SET Estatus = @estatus WHERE VentaID = @id";
        using var command = new SqlCommand(sql, connection);
        var entity = sale.ToEntity();
        command.Parameters.AddWithValue("@id", entity.VentaID);
        command.Parameters.AddWithValue("@estatus", entity.Estatus);
        await command.ExecuteNonQueryAsync(ct);
    }

    public async Task<bool> CancelAsync(int saleId, CancellationToken ct = default)
    {
        using var connection = (SqlConnection)await _connectionFactory.CreateConnectionAsync();
        const string sql = "UPDATE Venta SET Estatus = 3 WHERE VentaID = @id";
        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", saleId);
        return await command.ExecuteNonQueryAsync(ct) > 0;
    }

    private static VentaEntity MapVenta(SqlDataReader reader) =>
        new VentaEntity(reader.GetInt32(reader.GetOrdinal("VentaID")), reader.GetString(reader.GetOrdinal("Folio")))
        {
            FechaVenta = reader.GetDateTime(reader.GetOrdinal("FechaVenta")),
            TotalArticulos = reader.GetInt32(reader.GetOrdinal("TotalArticulos")),
            TotalVenta = reader.GetDecimal(reader.GetOrdinal("TotalVenta")),
            Estatus = reader.GetByte(reader.GetOrdinal("Estatus"))
        };

    private static DetalleVentaEntity MapDetalle(SqlDataReader reader) =>
        new DetalleVentaEntity(
            reader.GetInt32(reader.GetOrdinal("DetalleID")),
            reader.GetInt32(reader.GetOrdinal("VentaID")),
            reader.GetInt32(reader.GetOrdinal("ProductoID"))
        )
        {
            PrecioUnitario = reader.GetDecimal(reader.GetOrdinal("PrecioUnitario")),
            Cantidad = reader.GetInt32(reader.GetOrdinal("Cantidad")),
            TotalDetalle = reader.GetDecimal(reader.GetOrdinal("TotalDetalle")),
            FechaInicioRegistro = reader.IsDBNull(reader.GetOrdinal("FechaInicioRegistro")) ? null : reader.GetDateTime(reader.GetOrdinal("FechaInicioRegistro")),
            FechaFinalRegistro = reader.IsDBNull(reader.GetOrdinal("FechaFinalRegistro")) ? null : reader.GetDateTime(reader.GetOrdinal("FechaFinalRegistro"))
        };

    private static Product MapProduct(SqlDataReader reader) =>
        new Product(
            reader.GetInt32(reader.GetOrdinal("ProductoID")),
            reader.GetString(reader.GetOrdinal("Nombre")),
            reader.GetString(reader.GetOrdinal("SKU")),
            reader.IsDBNull(reader.GetOrdinal("Marca")) ? string.Empty : reader.GetString(reader.GetOrdinal("Marca")),
            reader.GetDecimal(reader.GetOrdinal("CurrentProductPrice")),
            reader.GetInt32(reader.GetOrdinal("Stock"))
        );

    private static Sale BuildSale(VentaEntity ventaEntity, List<(DetalleVentaEntity Entity, Product Product)> details)
    {
        var productsMap = details.ToDictionary(d => d.Entity.ProductoID, d => d.Product);
        var sale = ventaEntity.ToDomain(details.Select(d => d.Entity), id => productsMap[id]);
        return sale;
    }
}
