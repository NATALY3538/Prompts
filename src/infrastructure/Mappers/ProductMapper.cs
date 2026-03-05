using utmmarket.Core.Entities;
using utmmarket.Infrastructure.Models.Data;

namespace utmmarket.Infrastructure.Mappers;

/// <summary>
/// Puente de datos (Mapper) para la entidad Product.
/// </summary>
public static class ProductMapper
{
    public static Product ToDomain(this ProductoEntity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        return new Product(
            productId: entity.ProductoID,
            name: entity.Nombre,
            sku: entity.SKU,
            brand: entity.Marca ?? string.Empty,
            price: entity.Precio,
            stock: entity.Stock
        );
    }

    public static ProductoEntity ToEntity(this Product domain)
    {
        ArgumentNullException.ThrowIfNull(domain);

        return new ProductoEntity(
            productoId: domain.ProductID,
            sku: domain.SKU
        )
        {
            Nombre = domain.Name,
            Marca = domain.Brand,
            Precio = domain.Price,
            Stock = domain.Stock
        };
    }
}
