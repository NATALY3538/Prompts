using utmmarket.Core.Entities;
using utmmarket.Core.Repositories;
using utmmarket.Core.UseCases;

namespace utmmarket.Application;

/// <summary>
/// Implementation of the use case for creating a new product.
/// </summary>
public sealed class CreateProductUseCaseImpl(IProductRepository repository) : ICreateProductUseCase
{
    public async Task<int> ExecuteAsync(Product product, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(product);

        // Business Rule: SKU must be unique.
        var existingProduct = await repository.GetBySkuAsync(product.SKU, ct);
        if (existingProduct != null)
        {
            throw new InvalidOperationException($"A product with SKU '{product.SKU}' already exists.");
        }

        return await repository.AddAsync(product, ct);
    }
}
