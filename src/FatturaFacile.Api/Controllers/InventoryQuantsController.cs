// <copyright file="InventoryQuantsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Inventory;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Inventory.Quants;
using FatturaFacile.Application.Responses;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The stock records of the active tenant (Laravel "StockQuantController", module "inventory"): what each bin holds of each item and lot.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/inventory/quants")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class InventoryQuantsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = InventoryLabelsController.Module;

    /// <summary>
    /// Lists the stock records, newest first, with the grid protocol. "warehouse_id", "warehouse_bin_id", "stock_item_id" and "lot_id"
    /// keep the records of one warehouse, bin, item or lot; "available_only" keeps the records with stock that is not held.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of stock records, or the bare values of a values request.</returns>
    [HttpGet("", Name = "inventory.quants.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<StockQuantDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var (warehouse, warehouseRequested) = InventoryQuery.Uuid(Request.Query, "warehouse_id");
        var (bin, binRequested) = InventoryQuery.Uuid(Request.Query, "warehouse_bin_id");
        var (item, itemRequested) = InventoryQuery.Uuid(Request.Query, "stock_item_id");
        var (lot, lotRequested) = InventoryQuery.Uuid(Request.Query, "lot_id");
        var query = new ListStockQuantsQuery(
            GridRequestReader.Read(Request.Query),
            warehouse,
            warehouseRequested,
            bin,
            binRequested,
            item,
            itemRequested,
            lot,
            lotRequested,
            InventoryQuery.Boolean(Request.Query, "available_only") ?? false);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("inventory.quants.listed", "Stock records retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Gets a stock record with its bin, item, lot and reservation status.
    /// </summary>
    /// <param name="id">The stock record to show.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stock record with its bin, item and lot.</returns>
    [HttpGet("{id:guid}", Name = "inventory.quants.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<StockQuantDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var quant = await mediator.Send(new GetStockQuantQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.quants.retrieved", "Stock record retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(quant, message));
    }

    /// <summary>
    /// Gets what the bins of a warehouse held at a past moment ("at", not in the future): today's stock with every later movement undone.
    /// "warehouse_id" is required and "stock_item_id" keeps one item.
    /// </summary>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The quantity each bin, item and lot held.</returns>
    [HttpGet("as-of", Name = "inventory.quants.as-of")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<StockBalanceAsOfDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> AsOf([FromServices] IValidator<GetStockBalanceAsOfQuery> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var query = await reader.EnsureTypesAsync(QuantPayload.AsOf(InventoryQuery.AsObject(Request.Query), reader), validator, cancellationToken).ConfigureAwait(false);
        var balances = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.quants.as_of", "Stock at the given moment retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(balances, message));
    }
}
