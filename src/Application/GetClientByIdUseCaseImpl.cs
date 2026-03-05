using utmmarket.Core.Entities;
using utmmarket.Core.Repositories;
using utmmarket.Core.UseCases;

namespace utmmarket.Application;

public sealed class GetClientByIdUseCaseImpl(IClienteRepository repository) : IGetClientByIdUseCase
{
    public Task<Client?> ExecuteAsync(int id, CancellationToken ct = default) => repository.GetByIdAsync(id, ct);
}
