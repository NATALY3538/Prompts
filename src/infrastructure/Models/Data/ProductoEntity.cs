namespace utmmarket.Infrastructure.Models.Data;

/// <summary>
/// Mapeo 1:1 con la tabla [Producto] de SQL Server.
/// Optimizado para Native AOT y C# 14.
/// </summary>
public partial class ProductoEntity(int productoId, string sku)
{
    private decimal _precio;
    private int _stock;

    public int ProductoID { get; init; } = productoId;
    public string SKU { get; init; } = sku;
    
    public string Nombre { get; set; } = string.Empty;
    public string? Marca { get; set; }

    public decimal Precio 
    { 
        get => _precio; 
        set => _precio = value >= 0 ? value : throw new ArgumentException("El precio no puede ser negativo."); 
    }

    public int Stock 
    { 
        get => _stock; 
        set => _stock = value >= 0 ? value : throw new ArgumentException("El stock no puede ser negativo."); 
    }
}
