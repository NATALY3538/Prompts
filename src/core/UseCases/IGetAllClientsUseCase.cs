using utmmarket.Core.Entities;

namespace utmmarket.Core.UseCases;

/// <summary>
/// Use Case for retrieving all clients using streaming (IAsyncEnumerable).
/// </summary>
public interface IGetAllClientsUseCase
{
    IAsyncEnumerable<Client> ExecuteAsync(CancellationToken ct = default);
}
