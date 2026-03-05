using utmmarket.Core.Entities;

namespace utmmarket.Core.UseCases;

/// <summary>
/// Use case for updating an existing product's general information.
/// </summary>
public interface IUpdateProductUseCase
{
    /// <summary>
    /// Executes the update of a product.
    /// </summary>
    /// <param name="product">The product domain model with updated values.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>A task representing the operation.</returns>
    Task ExecuteAsync(Product product, CancellationToken ct = default);
}
