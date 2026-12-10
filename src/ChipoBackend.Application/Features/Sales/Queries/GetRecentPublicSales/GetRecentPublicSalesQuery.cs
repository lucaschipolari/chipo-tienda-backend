using ChipoBackend.Domain.Entities.Catalog;
using ChipoBackend.Domain.Interfaces.Repositories;
using MediatR;

namespace ChipoBackend.Application.Features.Sales.Queries.GetRecentPublicSales;

/// <summary>
/// Venta reciente anonimizada para la "prueba social" del storefront.
/// No expone datos del cliente (ni nombre, ni monto): solo qué se vendió y cuándo.
/// </summary>
public record RecentPublicSaleDto(Guid ProductId, string ProductName, string ImageUrl, DateTime SoldAt, string Buyer);

/// <summary>Últimas ventas del historial (productos publicados con imagen) para rotar en la tienda.</summary>
public record GetRecentPublicSalesQuery(int Take = 20) : IRequest<IReadOnlyList<RecentPublicSaleDto>>;

public class GetRecentPublicSalesQueryHandler(
    ISaleRepository saleRepository,
    IProductRepository productRepository
) : IRequestHandler<GetRecentPublicSalesQuery, IReadOnlyList<RecentPublicSaleDto>>
{
    public async Task<IReadOnlyList<RecentPublicSaleDto>> Handle(GetRecentPublicSalesQuery request, CancellationToken ct)
    {
        var take = Math.Clamp(request.Take, 1, 40);

        // Productos publicados -> imagen principal (para que el link y la foto funcionen).
        var products = await productRepository.GetAllForPricingAsync(ct);
        var info = products
            .Where(p => p.Status == ProductStatus.Published)
            .ToDictionary(
                p => p.Id,
                p => new
                {
                    Name = p.Name,
                    Image = p.Images.OrderBy(i => i.DisplayOrder).FirstOrDefault()?.Url
                });

        // Traemos más ventas de las que necesitamos: algunas pueden ser de productos
        // ya despublicados o sin imagen, y se descartan.
        var sales = await saleRepository.GetRecentWithItemsAsync(take * 4, ct);

        var result = new List<RecentPublicSaleDto>();
        var seen = new HashSet<Guid>(); // evita repetir el mismo producto seguido/duplicado

        foreach (var sale in sales.OrderByDescending(s => s.CreatedAt))
        {
            var buyer = InitialOf(sale.CustomerName);
            if (buyer is null) continue; // sin nombre -> no mostramos (siempre va con inicial)

            foreach (var item in sale.Items)
            {
                if (!info.TryGetValue(item.ProductId, out var p)) continue; // no publicado / inexistente
                if (string.IsNullOrWhiteSpace(p.Image)) continue;           // sin foto
                if (!seen.Add(item.ProductId)) continue;                    // ya está en la lista

                result.Add(new RecentPublicSaleDto(
                    item.ProductId,
                    p.Name,
                    p.Image!,
                    DateTime.SpecifyKind(sale.CreatedAt, DateTimeKind.Utc),
                    buyer));
                break; // un ítem por venta
            }
            if (result.Count >= take) break;
        }

        return result;
    }

    /// <summary>Primera inicial del nombre del comprador, anonimizada: "Maximiliano ..." -> "M.".</summary>
    private static string? InitialOf(string? name)
    {
        if (string.IsNullOrWhiteSpace(name)) return null;
        var trimmed = name.TrimStart();
        var c = trimmed.FirstOrDefault(char.IsLetter);
        return c == default ? null : $"{char.ToUpperInvariant(c)}.";
    }
}
