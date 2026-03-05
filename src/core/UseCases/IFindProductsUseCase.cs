using utmmarket.Core.Entities;
using utmmarket.Core.Repositories;

namespace utmmarket.Core.UseCases;

/// <summary>
/// Use case for finding products based on specific criteria.
/// </summary>
public interface IFindProductsUseCase
{
    /// <summary>
    /// Executes a filtered search for products.
    /// </summary>
    /// <param name="filter">The filtering criteria.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>A collection of products matching the criteria.</returns>
    Task<IEnumerable<Product>> ExecuteAsync(ProductFilter filter, CancellationToken ct = default);
}
