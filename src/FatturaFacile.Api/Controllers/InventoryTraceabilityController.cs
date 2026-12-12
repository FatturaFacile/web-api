// <copyright file="InventoryTraceabilityController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Inventory;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Inventory.Traceability;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The traceability graphs that start from a document of the active tenant (Laravel "StockLotController::ddtGraph", module "inventory").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/inventory/traceability")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class InventoryTraceabilityController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Reads the genealogy graph that starts from a delivery note: the graph of the lot of the serial numbers shipped on it, rooted at the
    /// delivery note. "direction" is "both" or "backward" (the default).
    /// </summary>
    /// <param name="deliveryNoteId">The delivery note.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The nodes, edges and summary of the graph.</returns>
    [HttpGet("ddt/{deliveryNoteId:guid}/graph", Name = "inventory.traceability.ddt.graph")]
    [ModuleAccess(InventoryLabelsController.Module)]
    [ProducesResponseType<ApiResponse<LotGraphDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeliveryNoteGraph(Guid deliveryNoteId, CancellationToken cancellationToken)
    {
        var graph = await mediator.Send(new GetDeliveryNoteGraphQuery(deliveryNoteId, InventoryQuery.Text(Request.Query, "direction")), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.traceability.ddt_graph", "Delivery note genealogy graph retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(graph, message));
    }
}
