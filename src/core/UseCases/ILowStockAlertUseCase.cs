using utmmarket.Core.Entities;

namespace utmmarket.Core.UseCases;

/// <summary>
/// Contract for the use case that identifies products with stock levels at or below a given threshold.
/// This interface follows the Interface Segregation Principle (ISP) by having a single responsibility.
/// </summary>
public interface ILowStockAlertUseCase
{
    /// <summary>
    /// Executes the business logic to retrieve products under a stock threshold.
    /// </summary>
    /// <param name="threshold">Maximum stock level to include in the alert.</param>
    /// <param name="ct">Cancellation token for asynchronous operation.</param>
    /// <returns>An asynchronous stream of products matching the criteria.</returns>
    IAsyncEnumerable<Product> ExecuteAsync(int threshold, CancellationToken ct = default);
}
