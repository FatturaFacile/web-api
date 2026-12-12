// <copyright file="WmsPickingLookupsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.Wms;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Wms.Lookups;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The lookups of the picking forms, module "wms" (Laravel "PickingLookupController").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/wms/picking/lookups")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class WmsPickingLookupsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the active shipping carriers and the stock item categories the picking forms choose from.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The carriers and the categories, by name.</returns>
    [HttpGet("", Name = "wms.picking.lookups")]
    [ModuleAccess(WmsModule.Key)]
    [ProducesResponseType<ApiResponse<PickingLookupsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var lookups = await mediator.Send(new GetPickingLookupsQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.picking_lookups_retrieved", "Picking lookups retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(lookups, message));
    }
}
