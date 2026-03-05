using utmmarket.Core.Entities;

namespace utmmarket.Core.UseCases;

/// <summary>
/// Use case for retrieving a specific product by its unique identifier.
/// </summary>
public interface IGetProductByIdUseCase
{
    /// <summary>
    /// Executes the retrieval of a product by its ID.
    /// </summary>
    /// <param name="productId">The product ID.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The product if found; otherwise, null.</returns>
    Task<Product?> ExecuteAsync(int productId, CancellationToken ct = default);
}
