namespace utmmarket.Core.Entities;

/// <summary>
/// Agregado de Venta que encapsula la lógica de negocio y colección de detalles.
/// </summary>
public sealed class Sale(int saleId, string folio)
{
    public int SaleID { get; init; } = saleId;
    public string Folio { get; init; } = folio ?? throw new ArgumentNullException(nameof(folio));
    
    /// <summary>
    /// Fecha de inicialización automática en tiempo de creación.
    /// </summary>
    public DateTime SaleDate { get; init; } = DateTime.Now;
    
    public SaleStatus Status { get; set; } = SaleStatus.Pending;

    /// <summary>
    /// Colección de detalles que componen la venta.
    /// </summary>
    public List<SaleDetail> Details { get; private set; } = new();

    /// <summary>
    /// Conteo dinámico de ítems vendidos.
    /// </summary>
    public int TotalItems => Details.Sum(d => d.Quantity);

    /// <summary>
    /// Sumatoria total de la venta basada en sus detalles.
    /// </summary>
    public decimal TotalSale => Details.Sum(d => d.TotalDetail);

    /// <summary>
    /// Método para agregar detalles a la venta con validación básica.
    /// </summary>
    public void AddDetail(Product product, int quantity)
    {
        if (product == null) throw new ArgumentNullException(nameof(product));
        if (quantity <= 0) throw new ArgumentException("La cantidad debe ser mayor a cero.");
        
        Details.Add(new SaleDetail(product, quantity));
    }
}
