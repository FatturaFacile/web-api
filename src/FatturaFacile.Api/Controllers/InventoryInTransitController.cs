// <copyright file="InventoryInTransitController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Inventory;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Inventory.Transfers;
using FatturaFacile.Application.Responses;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The stock in transit between the warehouses of the active tenant (Laravel "LocationTopologyController::inTransit", module "inventory").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/inventory/in-transit")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class InventoryInTransitController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Lists the transfer lines shipped and not yet fully received, with the shipped, received, damaged and outstanding quantities;
    /// "destination_warehouse_id" keeps the transfers to one warehouse.
    /// </summary>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lines in transit.</returns>
    [HttpGet("", Name = "inventory.in-transit")]
    [ModuleAccess(InventoryLabelsController.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<InTransitLineDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index([FromServices] IValidator<ListInTransitQuery> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var query = new ListInTransitQuery { DestinationWarehouseId = reader.ReadGuid(InventoryQuery.AsObject(Request.Query), "destination_warehouse_id") };
        query = await reader.EnsureTypesAsync(query, validator, cancellationToken).ConfigureAwait(false);
        var lines = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.in_transit.listed", "Stock in transit retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(lines, message));
    }
}
