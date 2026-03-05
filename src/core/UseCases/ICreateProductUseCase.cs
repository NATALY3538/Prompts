using utmmarket.Core.Entities;

namespace utmmarket.Core.UseCases;

/// <summary>
/// Use case for creating a new product in the system.
/// </summary>
public interface ICreateProductUseCase
{
    /// <summary>
    /// Executes the creation of a new product.
    /// </summary>
    /// <param name="product">The product domain model to create.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The ID of the newly created product.</returns>
    Task<int> ExecuteAsync(Product product, CancellationToken ct = default);
}
