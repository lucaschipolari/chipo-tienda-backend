using ChipoBackend.Domain.Common;

namespace ChipoBackend.Domain.Entities.Marketing;

/// <summary>
/// Nuevo ingreso: cada slide del carrusel de "Próximos/Nuevos ingresos" del tope
/// de la tienda. Se carga desde el panel (frase, foto, fecha de llegada) y el
/// front lo muestra sin que el cliente tenga que buscarlo.
/// </summary>
public class NewArrival : AuditableEntity
{
    public string Name { get; private set; } = null!;   // ej "MYSLF"
    public string? Brand { get; private set; }           // ej "Yves Saint Laurent"
    public string? Variant { get; private set; }         // ej "Eau de Toilette Intense"
    public string? Blurb { get; private set; }           // la frase/descripción corta
    public string ImageUrl { get; private set; } = null!;
    public string? Eta { get; private set; }             // fecha de llegada, ej "22/12" (null = ya disponible)
    public Guid? ProductId { get; private set; }         // producto vinculado (opcional)
    public int DisplayOrder { get; private set; }
    public bool IsActive { get; private set; } = true;

    private NewArrival() { }

    public static NewArrival Create(string name, string? brand, string? variant, string? blurb,
        string imageUrl, string? eta, Guid? productId, int displayOrder, bool isActive)
    {
        return new NewArrival
        {
            Name = name,
            Brand = brand,
            Variant = variant,
            Blurb = blurb,
            ImageUrl = imageUrl,
            Eta = eta,
            ProductId = productId,
            DisplayOrder = displayOrder,
            IsActive = isActive,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
        };
    }

    public void Update(string name, string? brand, string? variant, string? blurb,
        string imageUrl, string? eta, Guid? productId, int displayOrder, bool isActive)
    {
        Name = name;
        Brand = brand;
        Variant = variant;
        Blurb = blurb;
        ImageUrl = imageUrl;
        Eta = eta;
        ProductId = productId;
        DisplayOrder = displayOrder;
        IsActive = isActive;
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetActive(bool active)
    {
        IsActive = active;
        UpdatedAt = DateTime.UtcNow;
    }
}
