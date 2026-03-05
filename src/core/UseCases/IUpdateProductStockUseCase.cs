namespace utmmarket.Core.UseCases;

/// <summary>
/// Use case for performing an atomic stock update for a product.
/// </summary>
public interface IUpdateProductStockUseCase
{
    /// <summary>
    /// Executes the stock update.
    /// </summary>
    /// <param name="productId">The ID of the product.</param>
    /// <param name="newStock">The new stock quantity.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>A task representing the operation.</returns>
    Task ExecuteAsync(int productId, int newStock, CancellationToken ct = default);
}
