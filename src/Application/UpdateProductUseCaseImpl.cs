using utmmarket.Core.Entities;
using utmmarket.Core.Repositories;
using utmmarket.Core.UseCases;

namespace utmmarket.Application;

/// <summary>
/// Implementation of the use case for updating a product.
/// </summary>
public sealed class UpdateProductUseCaseImpl(IProductRepository repository) : IUpdateProductUseCase
{
    public async Task ExecuteAsync(Product product, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(product);

        var existingProduct = await repository.GetByIdAsync(product.ProductID, ct);
        if (existingProduct == null)
        {
            throw new KeyNotFoundException($"Product with ID {product.ProductID} not found.");
        }

        await repository.UpdateAsync(product, ct);
    }
}
