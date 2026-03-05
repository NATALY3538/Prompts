using utmmarket.Core.Entities;
using utmmarket.Core.Repositories;
using utmmarket.Core.UseCases;

namespace utmmarket.Application;

/// <summary>
/// Implementation of the use case for finding products based on filters.
/// </summary>
public sealed class FindProductsUseCaseImpl(IProductRepository repository) : IFindProductsUseCase
{
    public Task<IEnumerable<Product>> ExecuteAsync(ProductFilter filter, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(filter);
        return repository.FindAsync(filter, ct);
    }
}
