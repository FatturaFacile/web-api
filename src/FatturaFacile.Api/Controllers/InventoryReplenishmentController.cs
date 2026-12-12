// <copyright file="InventoryReplenishmentController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Inventory;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Procurement;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Inventory.Replenishment;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// What the reorder rules of the active tenant suggest now (Laravel "ReplenishmentController::suggestions", module "inventory").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/inventory/replenishment")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class InventoryReplenishmentController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Lists the replenishment situation of each reorder rule: the stock the warehouse can still give (on hand minus reserved, outside
    /// quarantine and transit zones), whether it is at or below the reorder point and the quantity to order. "warehouse_id" keeps one
    /// warehouse and "only_needed" the rules that need replenishment.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The suggestions.</returns>
    [HttpGet("suggestions", Name = "inventory.replenishment.suggestions")]
    [ModuleAccess(InventoryLabelsController.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ReplenishmentSuggestionDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Suggestions(CancellationToken cancellationToken)
    {
        var (warehouse, warehouseRequested) = InventoryQuery.Uuid(Request.Query, "warehouse_id");
        var onlyNeeded = InventoryQuery.Boolean(Request.Query, "only_needed") ?? false;
        var suggestions = await mediator.Send(new ListReplenishmentSuggestionsQuery(warehouse, warehouseRequested, onlyNeeded), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.replenishment.suggested", "Replenishment suggestions retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(suggestions, message));
    }

    /// <summary>
    /// Hands the reorder rules at or below their reorder point over to the procurement module as purchase suggestions; it needs the write
    /// right of both modules. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The suggestions that were created.</returns>
    [HttpPost("hand-off", Name = "inventory.replenishment.hand-off")]
    [ModuleAccess(InventoryLabelsController.Module, ModuleAccessLevel.Write)]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ReplenishmentHandOffDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> HandOff(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new HandOffReplenishmentCommand(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.replenishment.handed_off", "Purchase suggestions created successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
