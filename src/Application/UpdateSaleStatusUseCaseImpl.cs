using utmmarket.Core.Entities;
using utmmarket.Core.Repositories;
using utmmarket.Core.UseCases;

namespace utmmarket.Application;

/// <summary>
/// Implementation of the use case for updating a sale status.
/// </summary>
public sealed class UpdateSaleStatusUseCaseImpl(ISaleRepository repository) : IUpdateSaleStatusUseCase
{
    public async Task<bool> ExecuteAsync(int saleId, SaleStatus newStatus, CancellationToken cancellationToken = default)
    {
        var sale = await repository.GetByIdAsync(saleId, cancellationToken);
        if (sale == null)
        {
            throw new KeyNotFoundException($"Sale with ID {saleId} not found.");
        }

        sale.Status = newStatus;
        await repository.UpdateAsync(sale, cancellationToken);
        return true;
    }
}
