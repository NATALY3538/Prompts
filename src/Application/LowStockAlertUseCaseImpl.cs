using System.Runtime.CompilerServices;
using utmmarket.Core.Entities;
using utmmarket.Core.Repositories;
using utmmarket.Core.UseCases;

namespace utmmarket.Application;

/// <summary>
/// Practical implementation of the LowStockAlertUseCase.
/// It interacts with the domain repository using optimized filters to ensure memory efficiency.
/// </summary>
public sealed class LowStockAlertUseCaseImpl(IProductRepository repository) : ILowStockAlertUseCase
{
    private readonly IProductRepository _repository = repository;

    /// <summary>
    /// Retrieves products with low stock. 
    /// Note: While IProductRepository.FindAsync returns IEnumerable, we transform it 
    /// to IAsyncEnumerable to maintain consistency with the streaming requirement 
    /// of the use case contract.
    /// </summary>
    public async IAsyncEnumerable<Product> ExecuteAsync(int threshold, [EnumeratorCancellation] CancellationToken ct = default)
    {
        var filter = new ProductFilter(MaxStock: threshold);
        var products = await _repository.FindAsync(filter, ct);

        foreach (var product in products)
        {
            if (ct.IsCancellationRequested) break;
            yield return product;
        }
    }
}
