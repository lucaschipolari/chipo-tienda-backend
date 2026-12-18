using ChipoBackend.Domain.Interfaces.Repositories;
using MediatR;

namespace ChipoBackend.Application.Features.NewArrivals;

public record GetNewArrivalsQuery(bool OnlyActive) : IRequest<IReadOnlyList<NewArrivalDto>>;

public class GetNewArrivalsQueryHandler(INewArrivalRepository repo)
    : IRequestHandler<GetNewArrivalsQuery, IReadOnlyList<NewArrivalDto>>
{
    public async Task<IReadOnlyList<NewArrivalDto>> Handle(GetNewArrivalsQuery request, CancellationToken ct)
    {
        var items = await repo.GetOrderedAsync(request.OnlyActive, ct);
        return items.Select(NewArrivalMapper.ToDto).ToList();
    }
}
