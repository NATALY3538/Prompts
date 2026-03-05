namespace utmmarket.Core.Entities;

/// <summary>
/// Representa un detalle individual dentro de una venta.
/// </summary>
public sealed class SaleDetail(Product product, int quantity)
{
    public Product Product { get; init; } = product ?? throw new ArgumentNullException(nameof(product));
    
    /// <summary>
    /// Captura del precio histÃ³rico al momento de la venta.
    /// </summary>
    public decimal UnitPrice { get; init; } = product.Price;
    
    public int Quantity { get; init; } = quantity > 0 ? quantity : throw new ArgumentException("La cantidad debe ser mayor a cero.");

    /// <summary>
    /// CÃ¡lculo dinÃ¡mico del total por este concepto.
    /// </summary>
    public decimal TotalDetail => UnitPrice * Quantity;

    // Nuevas columnas de control de fechas
    public DateTime? FechaInicioRegistro { get; set; }
    public DateTime? FechaFinalRegistro { get; set; }
}
