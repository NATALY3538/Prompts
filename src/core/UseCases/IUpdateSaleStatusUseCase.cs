using utmmarket.Core.Entities;

namespace utmmarket.Core.UseCases;

/// <summary>
/// Use case for updating only the status property of an existing sale.
/// </summary>
public interface IUpdateSaleStatusUseCase
{
    /// <summary>
    /// Executes the update of a sale's status.
    /// </summary>
    /// <param name="saleId">The ID of the sale to update.</param>
    /// <param name="newStatus">The new status to apply.</param>
    /// <param name="cancellationToken">Cooperative cancellation token.</param>
    /// <returns>True if the status was successfully updated.</returns>
    Task<bool> ExecuteAsync(int saleId, SaleStatus newStatus, CancellationToken cancellationToken = default);
}
