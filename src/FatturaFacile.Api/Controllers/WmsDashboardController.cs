// <copyright file="WmsDashboardController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.Wms;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Wms.Dashboard;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The live dashboard of the warehouse operations, module "wms" (Laravel "DashboardController").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/wms/dashboard")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class WmsDashboardController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Reads the stock alerts, the inbound and outbound queues, the dock doors, the throughput and the open tasks of the warehouses.
    /// </summary>
    /// <param name="days">The days to measure (1 to 90); 14 when not sent.</param>
    /// <param name="warehouseId">The warehouse to keep.</param>
    /// <param name="operatingHours">The operating hours of a day (1 to 24); 16 when not sent.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The dashboard.</returns>
    [HttpGet("", Name = "wms.dashboard")]
    [ModuleAccess(WmsModule.Key)]
    [ProducesResponseType<ApiResponse<WmsDashboardDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Summary(
        [FromQuery(Name = "days")] string? days,
        [FromQuery(Name = "warehouse_id")] string? warehouseId,
        [FromQuery(Name = "operating_hours")] string? operatingHours,
        CancellationToken cancellationToken)
    {
        var dashboard = await mediator.Send(new GetWmsDashboardQuery(days, warehouseId, operatingHours), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.dashboard_retrieved", "WMS dashboard retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(dashboard, message));
    }
}
