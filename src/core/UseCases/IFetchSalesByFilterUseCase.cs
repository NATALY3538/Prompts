using utmmarket.Core.Entities;
using utmmarket.Core.Repositories;

namespace utmmarket.Core.UseCases;

/// <summary>
/// Use case for retrieving sales that match specific filtering criteria.
/// </summary>
public interface IFetchSalesByFilterUseCase
{
    /// <summary>
    /// Executes a filtered search for sales.
    /// </summary>
    /// <param name="filter">The search criteria domain object.</param>
    /// <param name="cancellationToken">Cooperative cancellation token.</param>
    /// <returns>A collection of Sale domain objects matching the filter.</returns>
    Task<IEnumerable<Sale>> ExecuteAsync(SaleFilter filter, CancellationToken cancellationToken = default);
}
