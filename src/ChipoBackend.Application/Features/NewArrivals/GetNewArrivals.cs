using ChipoBackend.Domain.Interfaces.Repositories;
using MediatR;

namespace ChipoBackend.Application.Features.NewArrivals;

public record GetNewArrivalsQuery(bool OnlyActive) : IRequest<IReadOnlyList<NewArrivalDto>>;

public class GetNewArrivalsQueryHandler(INewArrivalRepository repo, IAppSettingRepository settings)
    : IRequestHandler<GetNewArrivalsQuery, IReadOnlyList<NewArrivalDto>>
{
    public async Task<IReadOnlyList<NewArrivalDto>> Handle(GetNewArrivalsQuery request, CancellationToken ct)
    {
        // El carrusel público respeta el interruptor global: si está apagado, no se muestra nada.
        if (request.OnlyActive)
        {
            var s = await settings.GetAsync(NewArrivalsSettings.EnabledKey, ct);
            if (!NewArrivalsSettings.ParseEnabled(s?.Value))
                return [];
        }

        var items = await repo.GetOrderedAsync(request.OnlyActive, ct);
        return items.Select(NewArrivalMapper.ToDto).ToList();
    }
}
