using utmmarket.Core.Entities;
using utmmarket.Core.Repositories;
using utmmarket.Core.UseCases;

namespace utmmarket.Application;

public sealed class CreateClientUseCaseImpl(IClienteRepository repository) : ICreateClientUseCase
{
    public Task<Client> ExecuteAsync(Client client, CancellationToken ct = default) => repository.AddAsync(client, ct);
}
