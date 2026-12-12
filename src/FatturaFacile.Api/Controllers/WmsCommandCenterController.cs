// <copyright file="WmsCommandCenterController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.Wms;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Wms.Map;
using FatturaFacile.Application.Wms.Overview;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The WMS command center, module "wms" (Laravel "CommandCenterController"): the overview of a warehouse and its map.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/wms")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class WmsCommandCenterController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Reads the overview of a warehouse: space use, load units, open tasks, shipments, carrier cutoffs and the dispatch trend.</summary>
    /// <param name="warehouseId">The warehouse; the primary active one when not sent.</param>
    /// <param name="days">The days of the dispatch trend (1 to 31); 7 when not sent.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The overview.</returns>
    [HttpGet("enterprise/overview", Name = "wms.enterprise.overview")]
    [ModuleAccess(WmsModule.Key)]
    [ProducesResponseType<ApiResponse<EnterpriseOverviewDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Overview(
        [FromQuery(Name = "warehouse_id")] string? warehouseId,
        [FromQuery(Name = "days")] string? days,
        CancellationToken cancellationToken)
    {
        var overview = await mediator.Send(new GetEnterpriseOverviewQuery(warehouseId, days), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.enterprise_overview_retrieved", "WMS overview retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(overview, message));
    }

    /// <summary>Reads the map of a warehouse: zones, aisles, racks, levels and bins with a bucket per bin for a metric.</summary>
    /// <param name="id">The warehouse.</param>
    /// <param name="metric">The metric: "occupancy" (default), "abc", "temperature" or "blocked".</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The map.</returns>
    [HttpGet("warehouses/{id:guid}/map", Name = "wms.warehouses.map")]
    [ModuleAccess(WmsModule.Key)]
    [ProducesResponseType<ApiResponse<WarehouseMapDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Map(Guid id, [FromQuery(Name = "metric")] string? metric, CancellationToken cancellationToken)
    {
        var map = await mediator.Send(new GetWarehouseMapQuery(id, metric), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.warehouse_map_retrieved", "Warehouse map retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(map, message));
    }
}
