using ChipoBackend.Application.Common.Exceptions;
using ChipoBackend.Application.Features.Products;
using ChipoBackend.Domain.Entities.Marketing;
using ChipoBackend.Domain.Interfaces;
using ChipoBackend.Domain.Interfaces.Repositories;
using FluentValidation;
using MediatR;

namespace ChipoBackend.Application.Features.NewArrivals;

// ─── Crear ──────────────────────────────────────────────────────────────────
public record CreateNewArrivalCommand(
    string Name, string? Brand, string? Variant, string? Blurb,
    string ImageUrl, string? Eta, Guid? ProductId, int DisplayOrder, bool IsActive
) : IRequest<Guid>;

public class CreateNewArrivalValidator : AbstractValidator<CreateNewArrivalCommand>
{
    public CreateNewArrivalValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.ImageUrl).NotEmpty().WithMessage("La foto es obligatoria.");
    }
}

public class CreateNewArrivalHandler(INewArrivalRepository repo, IUnitOfWork uow)
    : IRequestHandler<CreateNewArrivalCommand, Guid>
{
    public async Task<Guid> Handle(CreateNewArrivalCommand r, CancellationToken ct)
    {
        var img = ImageUrlHelper.Normalize(r.ImageUrl);
        var entity = NewArrival.Create(r.Name.Trim(), Clean(r.Brand), Clean(r.Variant), Clean(r.Blurb),
            img, Clean(r.Eta), r.ProductId, r.DisplayOrder, r.IsActive);
        await repo.AddAsync(entity, ct);
        await uow.SaveChangesAsync(ct);
        return entity.Id;
    }

    internal static string? Clean(string? s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim();
}

// ─── Actualizar ─────────────────────────────────────────────────────────────
public record UpdateNewArrivalCommand(
    Guid Id, string Name, string? Brand, string? Variant, string? Blurb,
    string ImageUrl, string? Eta, Guid? ProductId, int DisplayOrder, bool IsActive
) : IRequest;

public class UpdateNewArrivalValidator : AbstractValidator<UpdateNewArrivalCommand>
{
    public UpdateNewArrivalValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.ImageUrl).NotEmpty().WithMessage("La foto es obligatoria.");
    }
}

public class UpdateNewArrivalHandler(INewArrivalRepository repo, IUnitOfWork uow)
    : IRequestHandler<UpdateNewArrivalCommand>
{
    public async Task Handle(UpdateNewArrivalCommand r, CancellationToken ct)
    {
        var entity = await repo.GetByIdAsync(r.Id, ct)
            ?? throw new NotFoundException($"Nuevo ingreso '{r.Id}' no encontrado.");
        var img = ImageUrlHelper.Normalize(r.ImageUrl);
        entity.Update(r.Name.Trim(), CreateNewArrivalHandler.Clean(r.Brand), CreateNewArrivalHandler.Clean(r.Variant),
            CreateNewArrivalHandler.Clean(r.Blurb), img, CreateNewArrivalHandler.Clean(r.Eta),
            r.ProductId, r.DisplayOrder, r.IsActive);
        repo.Update(entity);
        await uow.SaveChangesAsync(ct);
    }
}

// ─── Activar/Desactivar ─────────────────────────────────────────────────────
public record ToggleNewArrivalCommand(Guid Id, bool IsActive) : IRequest;

public class ToggleNewArrivalHandler(INewArrivalRepository repo, IUnitOfWork uow)
    : IRequestHandler<ToggleNewArrivalCommand>
{
    public async Task Handle(ToggleNewArrivalCommand r, CancellationToken ct)
    {
        var entity = await repo.GetByIdAsync(r.Id, ct)
            ?? throw new NotFoundException($"Nuevo ingreso '{r.Id}' no encontrado.");
        entity.SetActive(r.IsActive);
        repo.Update(entity);
        await uow.SaveChangesAsync(ct);
    }
}

// ─── Eliminar ───────────────────────────────────────────────────────────────
public record DeleteNewArrivalCommand(Guid Id) : IRequest;

public class DeleteNewArrivalHandler(INewArrivalRepository repo, IUnitOfWork uow)
    : IRequestHandler<DeleteNewArrivalCommand>
{
    public async Task Handle(DeleteNewArrivalCommand r, CancellationToken ct)
    {
        var entity = await repo.GetByIdAsync(r.Id, ct)
            ?? throw new NotFoundException($"Nuevo ingreso '{r.Id}' no encontrado.");
        repo.Remove(entity);
        await uow.SaveChangesAsync(ct);
    }
}
