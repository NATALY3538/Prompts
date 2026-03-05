using utmmarket.Core.Repositories;
using utmmarket.Core.UseCases;

namespace utmmarket.Application;

/// <summary>
/// Implementation of the use case for updating a product's stock.
/// </summary>
public sealed class UpdateProductStockUseCaseImpl(IProductRepository repository) : IUpdateProductStockUseCase
{
    public async Task ExecuteAsync(int productId, int newStock, CancellationToken ct = default)
    {
        if (newStock < 0)
        {
            throw new ArgumentException("Stock cannot be negative.", nameof(newStock));
        }

        var product = await repository.GetByIdAsync(productId, ct);
        if (product == null)
        {
            throw new KeyNotFoundException($"Product with ID {productId} not found.");
        }

        await repository.UpdateStockAsync(productId, newStock, ct);
    }
}
