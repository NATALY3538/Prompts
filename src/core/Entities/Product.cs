namespace utmmarket.Core.Entities;

/// <summary>
/// Entidad pura de dominio que representa un Producto con validaciones de negocio.
/// </summary>
public sealed class Product(int productId, string name, string sku, string brand, decimal price, int stock)
{
    private decimal _price = price >= 0 ? price : throw new ArgumentException("El precio no puede ser negativo.");
    private int _stock = stock >= 0 ? stock : throw new ArgumentException("El stock no puede ser negativo.");

    public int ProductID { get; init; } = productId;
    public string Name { get; set; } = name;
    public string SKU { get; set; } = sku;
    public string Brand { get; set; } = brand;

    public decimal Price
    {
        get => _price;
        set => _price = value < 0 ? throw new ArgumentException("El precio no puede ser negativo.") : value;
    }

    public int Stock
    {
        get => _stock;
        set => _stock = value < 0 ? throw new ArgumentException("El stock no puede ser negativo.") : value;
    }

    public override string ToString() => $"[{ProductID}] {Name} ({SKU}) - {Price:C} (Stock: {Stock})";
}
