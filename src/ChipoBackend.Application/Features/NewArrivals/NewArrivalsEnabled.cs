using ChipoBackend.Domain.Entities.Config;
using ChipoBackend.Domain.Interfaces;
using ChipoBackend.Domain.Interfaces.Repositories;
using MediatR;

namespace ChipoBackend.Application.Features.NewArrivals;

/// <summary>Interruptor global del carrusel de nuevos ingresos (se guarda en AppSettings).</summary>
public static class NewArrivalsSettings
{
    public const string EnabledKey = "new_arrivals_enabled";

    public static bool ParseEnabled(string? value)
        => string.IsNullOrWhiteSpace(value) || !string.Equals(value.Trim(), "false", StringComparison.OrdinalIgnoreCase);
}

// ── Query ────────────────────────────────────────────────────────────────────
public record GetNewArrivalsEnabledQuery : IRequest<bool>;

public class GetNewArrivalsEnabledQueryHandler(IAppSettingRepository settings)
    : IRequestHandler<GetNewArrivalsEnabledQuery, bool>
{
    public async Task<bool> Handle(GetNewArrivalsEnabledQuery request, CancellationToken ct)
    {
        var s = await settings.GetAsync(NewArrivalsSettings.EnabledKey, ct);
        return NewArrivalsSettings.ParseEnabled(s?.Value);
    }
}

// ── Command ──────────────────────────────────────────────────────────────────
public record SetNewArrivalsEnabledCommand(bool Enabled) : IRequest;

public class SetNewArrivalsEnabledCommandHandler(IAppSettingRepository settings, IUnitOfWork uow)
    : IRequestHandler<SetNewArrivalsEnabledCommand>
{
    public async Task Handle(SetNewArrivalsEnabledCommand request, CancellationToken ct)
    {
        var value = request.Enabled ? "true" : "false";
        var existing = await settings.GetAsync(NewArrivalsSettings.EnabledKey, ct);
        if (existing is null)
            settings.Add(AppSetting.Create(NewArrivalsSettings.EnabledKey, value));
        else
            existing.SetValue(value);
        await uow.SaveChangesAsync(ct);
    }
}
