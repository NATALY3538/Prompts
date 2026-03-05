using utmmarket.Core.Entities;

namespace utmmarket.Core.UseCases;

/// <summary>
/// Use case for orchestrating the business logic required to create a new sale.
/// </summary>
public interface ICreateSaleUseCase
{
    /// <summary>
    /// Executes the creation of a new sale.
    /// </summary>
    /// <param name="sale">The Sale aggregate root to be persisted.</param>
    /// <param name="cancellationToken">Cooperative cancellation token.</param>
    /// <returns>The persisted Sale aggregate with its assigned Identity.</returns>
    Task<Sale> ExecuteAsync(Sale sale, CancellationToken cancellationToken = default);
}
