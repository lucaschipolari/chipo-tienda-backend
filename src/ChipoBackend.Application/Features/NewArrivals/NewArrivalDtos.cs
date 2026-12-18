using ChipoBackend.Domain.Entities.Marketing;

namespace ChipoBackend.Application.Features.NewArrivals;

public record NewArrivalDto(
    Guid Id,
    string Name,
    string? Brand,
    string? Variant,
    string? Blurb,
    string ImageUrl,
    string? Eta,
    Guid? ProductId,
    int DisplayOrder,
    bool IsActive,
    DateTime CreatedAt);

public static class NewArrivalMapper
{
    public static NewArrivalDto ToDto(NewArrival x) => new(
        x.Id, x.Name, x.Brand, x.Variant, x.Blurb, x.ImageUrl, x.Eta,
        x.ProductId, x.DisplayOrder, x.IsActive, x.CreatedAt);
}
