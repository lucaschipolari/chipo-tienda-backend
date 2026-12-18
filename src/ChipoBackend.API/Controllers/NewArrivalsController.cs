using ChipoBackend.Application.Features.NewArrivals;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChipoBackend.API.Controllers;

[Route("api/new-arrivals")]
public class NewArrivalsController : BaseApiController
{
    /// <summary>Carrusel público: solo ingresos activos, ordenados.</summary>
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetActive(CancellationToken ct)
        => Ok(await Mediator.Send(new GetNewArrivalsQuery(true), ct));

    /// <summary>Todos los ingresos (activos e inactivos) — panel.</summary>
    [HttpGet("all")]
    [Authorize(Roles = "SuperAdmin,Admin,Supervisor")]
    public async Task<IActionResult> GetAll(CancellationToken ct)
        => Ok(await Mediator.Send(new GetNewArrivalsQuery(false), ct));

    /// <summary>Estado del interruptor global del carrusel — panel.</summary>
    [HttpGet("enabled")]
    [Authorize(Roles = "SuperAdmin,Admin,Supervisor")]
    public async Task<IActionResult> GetEnabled(CancellationToken ct)
        => Ok(new { enabled = await Mediator.Send(new GetNewArrivalsEnabledQuery(), ct) });

    /// <summary>Prende o apaga el carrusel completo.</summary>
    [HttpPut("enabled")]
    [Authorize(Roles = "SuperAdmin,Admin,Supervisor")]
    public async Task<IActionResult> SetEnabled([FromBody] NewArrivalStatusRequest body, CancellationToken ct)
    {
        await Mediator.Send(new SetNewArrivalsEnabledCommand(body.IsActive), ct);
        return NoContent();
    }

    [HttpPost]
    [Authorize(Roles = "SuperAdmin,Admin,Supervisor")]
    public async Task<IActionResult> Create([FromBody] CreateNewArrivalCommand command, CancellationToken ct)
    {
        var id = await Mediator.Send(command, ct);
        return Ok(new { id });
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "SuperAdmin,Admin,Supervisor")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateNewArrivalCommand command, CancellationToken ct)
    {
        if (id != command.Id) return BadRequest("El ID de la ruta no coincide con el del body.");
        await Mediator.Send(command, ct);
        return NoContent();
    }

    [HttpPatch("{id:guid}/status")]
    [Authorize(Roles = "SuperAdmin,Admin,Supervisor")]
    public async Task<IActionResult> ToggleStatus(Guid id, [FromBody] NewArrivalStatusRequest body, CancellationToken ct)
    {
        await Mediator.Send(new ToggleNewArrivalCommand(id, body.IsActive), ct);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "SuperAdmin,Admin")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await Mediator.Send(new DeleteNewArrivalCommand(id), ct);
        return NoContent();
    }
}

public record NewArrivalStatusRequest(bool IsActive);
