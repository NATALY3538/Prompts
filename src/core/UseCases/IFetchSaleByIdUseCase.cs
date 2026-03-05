using utmmarket.Core.Entities;

namespace utmmarket.Core.UseCases;

/// <summary>
/// Use case for retrieving a single sale by its unique identifier.
/// </summary>
public interface IFetchSaleByIdUseCase
{
    /// <summary>
    /// Executes the retrieval of a specific sale.
    /// </summary>
    /// <param name="saleId">The unique ID of the sale.</param>
    /// <param name="cancellationToken">Cooperative cancellation token.</param>
    /// <returns>The Sale domain object if found; otherwise, null.</returns>
    Task<Sale?> ExecuteAsync(int saleId, CancellationToken cancellationToken = default);
}
