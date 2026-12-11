// <copyright file="InventoryItemsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Inventory;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Inventory.Items;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The stock items of the active tenant (Laravel "StockItemController", module "inventory"): the master records of what the
/// warehouses keep.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/inventory/items")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class InventoryItemsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = InventoryLabelsController.Module;

    /// <summary>
    /// Lists the stock items by SKU with their category and the stock summed over every bin. Filters: "category_id", "tracking_type"
    /// and "search" (SKU, name or EAN-13 barcode).
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of items, or the bare values of a values request.</returns>
    [HttpGet("", Name = "inventory.items.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<StockItemDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var (category, requested) = InventoryQuery.Uuid(Request.Query, "category_id");
        var query = new ListStockItemsQuery(GridRequestReader.Read(Request.Query), category, requested, InventoryQuery.Text(Request.Query, "tracking_type"), InventoryQuery.Text(Request.Query, "search"));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("inventory.items.listed", "Stock items retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Creates a stock item. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The fields of the new item.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stock item.</returns>
    [HttpPost("", Name = "inventory.items.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<StockItemDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateStockItemCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = await reader.EnsureTypesAsync(StockItemPayload.Create(body, reader), validator, cancellationToken).ConfigureAwait(false);
        var item = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.items.created", "Stock item created successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(item, message));
    }

    /// <summary>
    /// Reads a stock item with its category and its stock in every bin.
    /// </summary>
    /// <param name="id">The item.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stock item.</returns>
    [HttpGet("{id:guid}", Name = "inventory.items.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<StockItemDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var item = await mediator.Send(new GetStockItemQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.items.retrieved", "Stock item retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(item, message));
    }

    /// <summary>
    /// Changes a stock item: only the fields that are sent change.
    /// </summary>
    /// <param name="id">The item.</param>
    /// <param name="body">The fields to change.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stock item.</returns>
    [HttpPut("{id:guid}", Name = "inventory.items.update")]
    [HttpPatch("{id:guid}")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<StockItemDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateStockItemCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = await reader.EnsureTypesAsync(StockItemPayload.Update(body, reader, id), validator, cancellationToken).ConfigureAwait(false);
        var item = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.items.updated", "Stock item updated successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(item, message));
    }

    /// <summary>
    /// Deletes a stock item that has no stock, movement or count line.
    /// </summary>
    /// <param name="id">The item.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An envelope without data.</returns>
    [HttpDelete("{id:guid}", Name = "inventory.items.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteStockItemCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.items.deleted", "Stock item deleted successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }
}
