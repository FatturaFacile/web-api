// <copyright file="InventoryValuationController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Inventory;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Inventory.Valuation;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Stock valuation of the active tenant (Laravel "StockValuationController" and "InventoryValuationConfigController", module "inventory"): the
/// valuation at a date, the daily snapshots and the valuation method of the categories and items.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/inventory/valuation")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class InventoryValuationController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = InventoryLabelsController.Module;

    /// <summary>
    /// Values the stock as it stood at the end of a day ("date", today or in the past, UTC), per item and warehouse, with the method of the item:
    /// moving average (the perpetual ledger average), FIFO (the latest receipts) or standard cost. "warehouse_id" limits the report to one
    /// warehouse and "valuation_method" forces one method for every item.
    /// </summary>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The valuation report.</returns>
    [HttpGet("at-date", Name = "inventory.valuation.at-date")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<ValuationReportDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> AtDate([FromServices] IValidator<GetValuationAtDateQuery> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var query = await reader.EnsureTypesAsync(ValuationPayload.AtDate(InventoryQuery.AsObject(Request.Query), reader), validator, cancellationToken).ConfigureAwait(false);
        var report = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.valuation.at_date", "Stock valuation retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(report, message));
    }

    /// <summary>
    /// Lists the FIFO cost layers, derived from the stock ledger: every receipt with what is left of it, oldest first. "item_id",
    /// "warehouse_id" and "lot_id" filter, "open_only" keeps the layers that still hold stock, "per_page" (1 to 200, default 50) and
    /// "page" paginate.
    /// </summary>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of cost layers.</returns>
    [HttpGet("cost-layers", Name = "inventory.valuation.cost-layers.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<InventoryCostLayerDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> CostLayers([FromServices] IValidator<ListCostLayersQuery> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var openOnly = InventoryQuery.Boolean(Request.Query, "open_only") ?? false;
        var query = await reader.EnsureTypesAsync(ValuationPayload.CostLayers(InventoryQuery.AsObject(Request.Query), reader, openOnly), validator, cancellationToken).ConfigureAwait(false);
        var page = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.valuation.cost_layers_listed", "Cost layers retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(page, message));
    }

    /// <summary>
    /// Values the stock on hand now per active item with the method of each item; "warehouse_id" limits the stock considered and
    /// "valuation_method" forces one method for every item.
    /// </summary>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The valuation summary.</returns>
    [HttpGet("summary", Name = "inventory.valuation.summary")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<ValuationSummaryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Summary([FromServices] IValidator<GetValuationSummaryQuery> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var query = await reader.EnsureTypesAsync(ValuationPayload.Summary(InventoryQuery.AsObject(Request.Query), reader), validator, cancellationToken).ConfigureAwait(false);
        var summary = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.valuation.summary", "Valuation summary retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(summary, message));
    }

    /// <summary>
    /// Lists the valuation method that applies to each item (its own, else the one of its category, else the weighted average) and where it
    /// comes from, ordered by SKU, with the grid protocol. "item_id" and "category_id" keep one item or the items of one category.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of items, or the bare values of a values request.</returns>
    [HttpGet("config", Name = "inventory.valuation.config")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ValuationConfigRowDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Config(CancellationToken cancellationToken)
    {
        var (item, _) = InventoryQuery.Uuid(Request.Query, "item_id");
        var (category, _) = InventoryQuery.Uuid(Request.Query, "category_id");
        var query = new ListValuationConfigQuery(GridRequestReader.Read(Request.Query), item, category);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("inventory.valuation.config_listed", "Valuation settings retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Changes the valuation method and the ledger accounts of an item category; an account that is not sent stays as it is. Only an owner or
    /// admin may. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The category.</param>
    /// <param name="body">The fields to change.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The category settings.</returns>
    [HttpPut("categories/{id:guid}", Name = "inventory.valuation.categories.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ValuationCategoryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdateCategory(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateValuationCategoryCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = await reader.EnsureTypesAsync(ValuationPayload.Category(body, reader, id), validator, cancellationToken).ConfigureAwait(false);
        var category = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.valuation.category_updated", "Category valuation updated successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(category, message));
    }

    /// <summary>
    /// Changes the valuation method, the standard cost, the weight and the volume of an item; a field that is not sent stays as it is and a
    /// null method makes the item follow its category. The ledger revaluation of the stock on hand is not ported. Only an owner or admin may.
    /// Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The item.</param>
    /// <param name="body">The fields to change.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The item settings.</returns>
    [HttpPut("items/{id:guid}", Name = "inventory.valuation.items.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ValuationItemDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdateItem(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateValuationItemCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = await reader.EnsureTypesAsync(ValuationPayload.Item(body, reader, id), validator, cancellationToken).ConfigureAwait(false);
        var item = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.valuation.item_updated", "Item valuation updated successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(item, message));
    }

    /// <summary>
    /// Stores, or refreshes, today's valuation of an item in a warehouse with the chosen method (default: the method of the item). Send an
    /// "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The item, the warehouse and the optional method.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The snapshot.</returns>
    [HttpPost("snapshot", Name = "inventory.valuation.snapshot")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<StockValuationSnapshotDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Snapshot([FromBody] JsonElement body, [FromServices] IValidator<CaptureValuationSnapshotCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = await reader.EnsureTypesAsync(ValuationPayload.Snapshot(body, reader), validator, cancellationToken).ConfigureAwait(false);
        var snapshot = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.valuation.snapshot_captured", "Valuation snapshot captured successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(snapshot, message));
    }
}
