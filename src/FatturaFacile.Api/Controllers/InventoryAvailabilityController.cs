// <copyright file="InventoryAvailabilityController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Inventory;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Inventory.Availability;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Stock availability of the active tenant (Laravel "AvailabilityController", module "inventory"): on-hand, reserved and available
/// quantities per bin with the allocation plan.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/inventory/availability")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class InventoryAvailabilityController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Gets the availability of the stock, optionally of one item and one warehouse.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The availability.</returns>
    [HttpGet("", Name = "inventory.availability.index")]
    [ModuleAccess(InventoryLabelsController.Module)]
    [ProducesResponseType<ApiResponse<AvailabilityDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var (item, _) = InventoryQuery.Uuid(Request.Query, "stock_item_id");
        var (warehouse, _) = InventoryQuery.Uuid(Request.Query, "warehouse_id");
        var availability = await mediator.Send(new GetAvailabilityQuery(item, warehouse), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.availability.retrieved", "Availability retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(availability, message));
    }
}
