using utmmarket.Core.Entities;
using utmmarket.Core.Repositories;
using utmmarket.Core.UseCases;

namespace utmmarket.Application;

/// <summary>
/// Implementation of the use case for fetching a sale by its ID.
/// </summary>
public sealed class FetchSaleByIdUseCaseImpl(ISaleRepository repository) : IFetchSaleByIdUseCase
{
    public Task<Sale?> ExecuteAsync(int saleId, CancellationToken cancellationToken = default)
    {
        return repository.GetByIdAsync(saleId, cancellationToken);
    }
}
