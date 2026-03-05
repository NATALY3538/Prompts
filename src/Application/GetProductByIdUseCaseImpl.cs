using utmmarket.Core.Entities;
using utmmarket.Core.Repositories;
using utmmarket.Core.UseCases;

namespace utmmarket.Application;

/// <summary>
/// Implementation of the use case for retrieving a product by its ID.
/// </summary>
public sealed class GetProductByIdUseCaseImpl(IProductRepository repository) : IGetProductByIdUseCase
{
    public Task<Product?> ExecuteAsync(int productId, CancellationToken ct = default)
    {
        return repository.GetByIdAsync(productId, ct);
    }
}
