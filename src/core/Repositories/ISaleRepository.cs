using utmmarket.Core.Entities;

namespace utmmarket.Core.Repositories;

/// <summary>
/// Criteria for filtering sales transactions.
/// Optimized for Native AOT by avoiding dynamic expressions.
/// </summary>
/// <param name="Folio">Specific folio to search for.</param>
/// <param name="Status">Filter by sale status.</param>
public record SaleFilter(
    string? Folio = null,
    SaleStatus? Status = null
)
{
    /// <summary>
    /// Start date for the search range (Sale date).
    /// </summary>
    public DateTime? StartDate { get; init; }

    /// <summary>
    /// End date for the search range (Sale date).
    /// </summary>
    public DateTime? EndDate { get; init; }

    /// <summary>
    /// Start date for the search range based on DetalleVenta.FechaInicioRegistro.
    /// </summary>
    public DateTime? RegistrationStartDate { get; init; }

    /// <summary>
    /// End date for the search range based on DetalleVenta.FechaFinalRegistro.
    /// </summary>
    public DateTime? RegistrationEndDate { get; init; }
}

/// <summary>
/// Repository contract for the Sale Aggregate Root.
/// Defines persistence operations using Domain entities exclusively.
/// </summary>
public interface ISaleRepository
{
    /// <summary>
    /// Retrieves all sales in the system as an asynchronous stream.
    /// Ideal for large datasets to minimize memory footprint in .NET 10.
    /// </summary>
    /// <param name="cancellationToken">Cooperative cancellation token.</param>
    /// <returns>An async stream of Sale aggregates.</returns>
    IAsyncEnumerable<Sale> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Finds a specific sale by its unique database identifier.
    /// Includes the deep loading of its SaleDetails.
    /// </summary>
    /// <param name="saleId">The unique ID of the sale.</param>
    /// <param name="cancellationToken">Cooperative cancellation token.</param>
    /// <returns>The Sale aggregate if found; otherwise, null.</returns>
    Task<Sale?> GetByIdAsync(int saleId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Finds a specific sale by its unique Folio string.
    /// </summary>
    /// <param name="folio">The business folio of the sale.</param>
    /// <param name="cancellationToken">Cooperative cancellation token.</param>
    /// <returns>The Sale aggregate if found; otherwise, null.</returns>
    Task<Sale?> GetByFolioAsync(string folio, CancellationToken cancellationToken = default);

    /// <summary>
    /// Searches for sales based on specific criteria.
    /// </summary>
    /// <param name="filter">The filter criteria object.</param>
    /// <param name="cancellationToken">Cooperative cancellation token.</param>
    /// <returns>A collection of sales matching the criteria.</returns>
    Task<IEnumerable<Sale>> FindAsync(SaleFilter filter, CancellationToken cancellationToken = default);

    /// <summary>
    /// Persists a new Sale aggregate into the system.
    /// </summary>
    /// <param name="sale">The new domain sale to persist.</param>
    /// <param name="cancellationToken">Cooperative cancellation token.</param>
    /// <returns>The persisted Sale aggregate with its generated Identity.</returns>
    Task<Sale> AddAsync(Sale sale, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing Sale aggregate and its associated details.
    /// Implementation should handle transactional integrity for the whole aggregate.
    /// </summary>
    /// <param name="sale">The domain sale with updated values.</param>
    /// <param name="cancellationToken">Cooperative cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task UpdateAsync(Sale sale, CancellationToken cancellationToken = default);

    /// <summary>
    /// Cancels a sale in the system.
    /// </summary>
    /// <param name="saleId">The ID of the sale to cancel.</param>
    /// <param name="cancellationToken">Cooperative cancellation token.</param>
    /// <returns>True if the cancellation was successful.</returns>
    Task<bool> CancelAsync(int saleId, CancellationToken cancellationToken = default);
}
