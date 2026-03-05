using utmmarket.Core.Entities;
using utmmarket.Core.Repositories;

namespace utmmarket.Core.UseCases;

/// <summary>
/// Use Case for searching clients based on specific criteria.
/// </summary>
public interface IFindClientsUseCase
{
    Task<IEnumerable<Client>> ExecuteAsync(ClienteFilter filter, CancellationToken ct = default);
}
