using ChipoBackend.Domain.Entities.Marketing;
using ChipoBackend.Domain.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ChipoBackend.Infrastructure.Persistence.Repositories;

public class NewArrivalRepository(AppDbContext context) : BaseRepository<NewArrival>(context), INewArrivalRepository
{
    public async Task<IReadOnlyList<NewArrival>> GetOrderedAsync(bool onlyActive, CancellationToken ct = default)
    {
        var q = DbSet.AsNoTracking().AsQueryable();
        if (onlyActive) q = q.Where(x => x.IsActive);
        return await q.OrderBy(x => x.DisplayOrder).ThenByDescending(x => x.CreatedAt).ToListAsync(ct);
    }
}
