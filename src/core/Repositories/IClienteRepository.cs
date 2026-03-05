using utmmarket.Core.Entities;

namespace utmmarket.Core.Repositories;

/// <summary>
/// Immutable filter object for querying clients.
/// Optimized for Native AOT and high-performance querying.
/// </summary>
/// <param name="FullName">Name filter (supports partial matches).</param>
/// <param name="Email">Email filter.</param>
/// <param name="IsActive">Status filter.</param>
public record ClienteFilter(
    string? FullName = null, 
    string? Email = null, 
    bool? IsActive = null);

/// <summary>
/// Repository contract for the 'Client' aggregate root.
/// Optimized for .NET 10 and Native AOT compatibility.
/// </summary>
public interface IClienteRepository
{
    /// <summary>
    /// Retrieves all clients via data streaming to optimize memory usage.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token for cooperative interruption.</param>
    /// <returns>An asynchronous stream of domain objects 'Client'.</returns>
    IAsyncEnumerable<Client> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves a client by its unique identifier.
    /// </summary>
    /// <param name="id">The client unique identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The 'Client' domain object or null if not found.</returns>
    Task<Client?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Searches for clients based on specific criteria.
    /// </summary>
    /// <param name="filter">The filter criteria object.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A collection of 'Client' domain objects matching the criteria.</returns>
    Task<IEnumerable<Client>> FindAsync(ClienteFilter filter, CancellationToken cancellationToken = default);

    /// <summary>
    /// Adds a new client to the persistence store.
    /// </summary>
    /// <param name="client">The domain entity to persist.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The persisted 'Client' with its generated identity.</returns>
    Task<Client> AddAsync(Client client, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing client in the persistence store.
    /// </summary>
    /// <param name="client">The domain entity with updated state.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    Task UpdateAsync(Client client, CancellationToken cancellationToken = default);
}
