using utmmarket.Core.Entities;

namespace utmmarket.Core.Repositories;

/// <summary>
/// Criterios de búsqueda filtrada para productos.
/// Diseñado para ser compatible con Native AOT al evitar expresiones dinámicas.
/// </summary>
public record ProductFilter(
    string? Name = null,
    string? SKU = null,
    string? Brand = null,
    decimal? MinPrice = null,
    decimal? MaxPrice = null,
    int? MinStock = null,
    int? MaxStock = null
);

/// <summary>
/// Contrato del repositorio de productos siguiendo principios de Clean Architecture.
/// Define las operaciones de persistencia trabajando exclusivamente con entidades de Dominio.
/// </summary>
public interface IProductRepository
{
    /// <summary>
    /// Obtiene todos los productos del catálogo.
    /// Utiliza IAsyncEnumerable para permitir el streaming de datos y optimizar la memoria.
    /// </summary>
    /// <param name="ct">Token de cancelación.</param>
    /// <returns>Flujo asíncrono de productos.</returns>
    IAsyncEnumerable<Product> GetAllAsync(CancellationToken ct = default);

    /// <summary>
    /// Busca un producto por su identificador único de base de datos.
    /// </summary>
    /// <param name="productId">ID del producto.</param>
    /// <param name="ct">Token de cancelación.</param>
    /// <returns>El producto si existe; de lo contrario, null.</returns>
    Task<Product?> GetByIdAsync(int productId, CancellationToken ct = default);

    /// <summary>
    /// Busca un producto por su código SKU único.
    /// </summary>
    /// <param name="sku">Código SKU.</param>
    /// <param name="ct">Token de cancelación.</param>
    /// <returns>El producto si existe; de lo contrario, null.</returns>
    Task<Product?> GetBySkuAsync(string sku, CancellationToken ct = default);

    /// <summary>
    /// Realiza una búsqueda filtrada de productos basada en criterios específicos.
    /// </summary>
    /// <param name="filter">Objeto con los criterios de filtrado.</param>
    /// <param name="ct">Token de cancelación.</param>
    /// <returns>Colección de productos que coinciden con el filtro.</returns>
    Task<IEnumerable<Product>> FindAsync(ProductFilter filter, CancellationToken ct = default);

    /// <summary>
    /// Registra un nuevo producto en el sistema.
    /// </summary>
    /// <param name="product">Entidad de dominio a persistir.</param>
    /// <param name="ct">Token de cancelación.</param>
    /// <returns>El ID asignado al nuevo producto.</returns>
    Task<int> AddAsync(Product product, CancellationToken ct = default);

    /// <summary>
    /// Actualiza la información general de un producto existente.
    /// </summary>
    /// <param name="product">Entidad de dominio con los cambios.</param>
    /// <param name="ct">Token de cancelación.</param>
    /// <returns>Task representativa de la operación.</returns>
    Task UpdateAsync(Product product, CancellationToken ct = default);

    /// <summary>
    /// Realiza una actualización atómica del stock de un producto.
    /// Optimizado para evitar la carga completa de la entidad en actualizaciones parciales.
    /// </summary>
    /// <param name="productId">ID del producto.</param>
    /// <param name="newStock">Nueva cantidad de stock.</param>
    /// <param name="ct">Token de cancelación.</param>
    /// <returns>Task representativa de la operación.</returns>
    Task UpdateStockAsync(int productId, int newStock, CancellationToken ct = default);

    /// <summary>
    /// Elimina un producto del sistema.
    /// </summary>
    /// <param name="productId">ID del producto a eliminar.</param>
    /// <param name="ct">Token de cancelación.</param>
    /// <returns>Verdadero si la eliminación fue exitosa.</returns>
    Task<bool> DeleteAsync(int productId, CancellationToken ct = default);
}
