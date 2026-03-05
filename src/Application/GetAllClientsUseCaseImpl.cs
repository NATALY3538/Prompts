using utmmarket.Core.Entities;
using utmmarket.Core.Repositories;
using utmmarket.Core.UseCases;

namespace utmmarket.Application;

public sealed class GetAllClientsUseCaseImpl(IClienteRepository repository) : IGetAllClientsUseCase
{
    public IAsyncEnumerable<Client> ExecuteAsync(CancellationToken ct = default) => repository.GetAllAsync(ct);
}
