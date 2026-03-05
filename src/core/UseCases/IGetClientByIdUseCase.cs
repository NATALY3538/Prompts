using utmmarket.Core.Entities;

namespace utmmarket.Core.UseCases;

/// <summary>
/// Use Case for retrieving a single client by its unique identifier.
/// </summary>
public interface IGetClientByIdUseCase
{
    Task<Client?> ExecuteAsync(int id, CancellationToken ct = default);
}
