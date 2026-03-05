using utmmarket.Core.Entities;

namespace utmmarket.Core.UseCases;

/// <summary>
/// Use Case for updating an existing client's information.
/// </summary>
public interface IUpdateClientUseCase
{
    Task ExecuteAsync(Client client, CancellationToken ct = default);
}
