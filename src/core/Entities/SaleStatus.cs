namespace utmmarket.Core.Entities;

/// <summary>
/// Representa el estatus de una venta dentro del ciclo de vida del negocio.
/// </summary>
public enum SaleStatus
{
    Pending,
    Paid,
    Cancelled,
    Delivered
}
