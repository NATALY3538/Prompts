namespace utmmarket.Infrastructure.Models.Data;

/// <summary>
/// Mapeo 1:1 con la tabla [Venta] de SQL Server.
/// </summary>
public partial class VentaEntity(int ventaId, string folio)
{
    public int VentaID { get; init; } = ventaId;
    public string Folio { get; init; } = folio;
    public DateTime FechaVenta { get; set; } = DateTime.Now;
    public byte Estatus { get; set; } = 1;
    public decimal TotalVenta { get; set; }
    public int TotalArticulos { get; set; }
}
