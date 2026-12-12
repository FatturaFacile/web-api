// <copyright file="InventoryPackingListsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Inventory.Packing;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The packing lists of the active tenant (Laravel "StockPackingController", module "inventory"): the packages, cartons and pallets of
/// what a pick list picked, with their weights and volume. A packing list is created from a pick list
/// ("POST /api/v1/inventory/pick-lists/{id}/packing-list").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/inventory/packing-lists")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class InventoryPackingListsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = InventoryLabelsController.Module;

    /// <summary>
    /// Gets a packing list with its packages and their contents.
    /// </summary>
    /// <param name="id">The packing list.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The packing list with its packages.</returns>
    [HttpGet("{id:guid}", Name = "inventory.packing-lists.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<PackingListDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var packing = await mediator.Send(new GetPackingListQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.packing_lists.retrieved", "Packing list retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(packing, message));
    }
}
