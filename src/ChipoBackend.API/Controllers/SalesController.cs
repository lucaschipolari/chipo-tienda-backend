using ChipoBackend.Application.Features.Sales.Commands.CreateSale;
using ChipoBackend.Application.Features.Sales.Commands.DeleteSale;
using ChipoBackend.Application.Features.Sales.Commands.UpdateSale;
using ChipoBackend.Application.Features.Sales.Queries.GetSaleById;
using ChipoBackend.Application.Features.Sales.Queries.GetSales;
using ChipoBackend.Application.Features.Sales.Queries.GetSalesReport;
using ChipoBackend.Application.Features.Sales.Queries.GetDecantSales;
using ChipoBackend.Application.Features.Sales.Queries.GetRecentPublicSales;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChipoBackend.API.Controllers;

[Route("api/[controller]")]
[Authorize(Roles = "SuperAdmin,Admin,Supervisor,Vendedor")]
public class SalesController : BaseApiController
{
    /// <summary>Listado paginado de ventas</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] Guid? customerId = null,
        [FromQuery] DateTime? from = null,
        [FromQuery] DateTime? to = null,
        [FromQuery] string? search = null,
        [FromQuery] Guid? productId = null,
        [FromQuery] string? paymentMethod = null,
        [FromQuery] string? channel = null,
        [FromQuery] decimal? minTotal = null,
        [FromQuery] decimal? maxTotal = null,
        CancellationToken ct = default)
    {
        var result = await Mediator.Send(new GetSalesQuery(
            page, pageSize, customerId, from, to, search, productId, paymentMethod, channel, minTotal, maxTotal), ct);
        return Ok(result);
    }

    /// <summary>Detalle de una venta</summary>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var result = await Mediator.Send(new GetSaleByIdQuery(id), ct);
        return Ok(result);
    }

    /// <summary>Decants vendidos por día (últimos 30), semana (últimas 12) o mes (últimos 12).</summary>
    [HttpGet("decants-sold")]
    [Authorize(Roles = "SuperAdmin,Admin,Supervisor")]
    public async Task<IActionResult> DecantsSold([FromQuery] string granularity = "day", CancellationToken ct = default)
        => Ok(await Mediator.Send(new GetDecantSalesQuery(granularity), ct));

    /// <summary>Ventas recientes anonimizadas para la prueba social del storefront (público).</summary>
    [HttpGet("recent-public")]
    [AllowAnonymous]
    public async Task<IActionResult> RecentPublic([FromQuery] int take = 20, CancellationToken ct = default)
        => Ok(await Mediator.Send(new GetRecentPublicSalesQuery(take), ct));

    /// <summary>Registrar una venta directa (descuenta stock inmediatamente)</summary>
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateSaleCommand command, CancellationToken ct)
    {
        var id = await Mediator.Send(command, ct);
        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    /// <summary>Editar datos de una venta (fecha, pago, notas, cliente)</summary>
    [HttpPut("{id:guid}")]
    [Authorize(Roles = "SuperAdmin,Admin,Supervisor")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateSaleCommand command, CancellationToken ct)
    {
        if (id != command.Id) return BadRequest("El ID de la ruta no coincide con el del body.");
        await Mediator.Send(command, ct);
        return NoContent();
    }

    /// <summary>Eliminar una venta</summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "SuperAdmin,Admin")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await Mediator.Send(new DeleteSaleCommand(id), ct);
        return NoContent();
    }

    /// <summary>Reporte de ventas por período con métricas y gráficas</summary>
    [HttpGet("report")]
    [Authorize(Roles = "SuperAdmin,Admin,Finance")]
    public async Task<IActionResult> GetReport(
        [FromQuery] DateTime from,
        [FromQuery] DateTime to,
        CancellationToken ct)
    {
        var result = await Mediator.Send(new GetSalesReportQuery(from, to), ct);
        return Ok(result);
    }
}
