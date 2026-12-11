// <copyright file="InventoryMovementsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Inventory;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Inventory.Movements;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The stock movements of the active tenant (Laravel "StockMovementController", module "inventory").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/inventory/movements")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class InventoryMovementsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Lists the stock movements, newest first. Filters: "stock_item_id", "warehouse_id" and "movement_type".
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of movements, or the bare values of a values request.</returns>
    [HttpGet("", Name = "inventory.movements.index")]
    [ModuleAccess(InventoryLabelsController.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<StockMovementDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var (item, itemRequested) = InventoryQuery.Uuid(Request.Query, "stock_item_id");
        var (warehouse, warehouseRequested) = InventoryQuery.Uuid(Request.Query, "warehouse_id");
        var query = new ListStockMovementsQuery(GridRequestReader.Read(Request.Query), item, itemRequested, warehouse, warehouseRequested, InventoryQuery.Text(Request.Query, "movement_type"));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("inventory.movements.listed", "Stock movements retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Relocates stock between two bins of the same warehouse: the source bin gives up the quantity, the destination bin receives
    /// it and one "INTERNAL_TRANSFER" movement is recorded. A restricted lot can only move into a quarantine area. Send an
    /// "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The item, warehouse, bins, quantity and optional lot, cost and reference.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The movement that was recorded.</returns>
    [HttpPost("transfer", Name = "inventory.movements.transfer")]
    [ModuleAccess(InventoryLabelsController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<StockMovementDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Transfer([FromBody] JsonElement body, [FromServices] IValidator<TransferStockCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = await reader.EnsureTypesAsync(TransferPayload.Create(body, reader), validator, cancellationToken).ConfigureAwait(false);
        var movement = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.movements.transferred", "Stock transferred successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(movement, message));
    }
}
