namespace utmmarket.Core.UseCases;

/// <summary>
/// Use Case for performing an atomic update of a client's active status.
/// </summary>
public interface IUpdateClientStatusUseCase
{
    Task<bool> ExecuteAsync(int id, bool isActive, CancellationToken ct = default);
}
