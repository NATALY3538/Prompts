namespace utmmarket.Infrastructure.Models.Data;

/// <summary>
/// Mapeo 1:1 con la tabla [DetalleVenta] de SQL Server.
/// </summary>
public partial class DetalleVentaEntity(int detalleId, int ventaId, int productoId)
{
    public int DetalleID { get; init; } = detalleId;
    public int VentaID { get; init; } = ventaId;
    public int ProductoID { get; init; } = productoId;
    public decimal PrecioUnitario { get; set; }
    public int Cantidad { get; set; }
    public decimal TotalDetalle { get; set; }
    public DateTime? FechaInicioRegistro { get; set; }
    public DateTime? FechaFinalRegistro { get; set; }
}
