using utmmarket.Core.Entities;

namespace utmmarket.Core.UseCases;

/// <summary>
/// Use case for retrieving all products in the catalog using streaming.
/// </summary>
public interface IGetAllProductsUseCase
{
    /// <summary>
    /// Executes the retrieval of all products.
    /// </summary>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>An async stream of products.</returns>
    IAsyncEnumerable<Product> ExecuteAsync(CancellationToken ct = default);
}
