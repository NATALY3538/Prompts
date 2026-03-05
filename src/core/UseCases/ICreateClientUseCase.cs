using utmmarket.Core.Entities;

namespace utmmarket.Core.UseCases;

/// <summary>
/// Use Case for registering a new client in the system.
/// </summary>
public interface ICreateClientUseCase
{
    Task<Client> ExecuteAsync(Client client, CancellationToken ct = default);
}
