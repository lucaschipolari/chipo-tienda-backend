using ChipoBackend.Domain.Entities.Marketing;

namespace ChipoBackend.Domain.Interfaces.Repositories;

public interface INewArrivalRepository : IRepository<NewArrival>
{
    Task<IReadOnlyList<NewArrival>> GetOrderedAsync(bool onlyActive, CancellationToken ct = default);
}
