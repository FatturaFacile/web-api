// <copyright file="InventoryPickListsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Inventory;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Inventory.Picking;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Pick lists of the active tenant (Laravel "StockPickListController", module "inventory"): the walk that takes the stock of a request,
/// guided stop by stop, with the confirmation of what was really picked.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/inventory/pick-lists")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class InventoryPickListsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = InventoryLabelsController.Module;

    /// <summary>
    /// Lists the pick lists, newest first, with the grid protocol.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of pick lists, or the bare values of a values request.</returns>
    [HttpGet("", Name = "inventory.pick-lists.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<StockPickListDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var (warehouse, requested) = InventoryQuery.Uuid(Request.Query, "warehouse_id");
        var query = new ListStockPickListsQuery(GridRequestReader.Read(Request.Query), warehouse, requested, InventoryQuery.Text(Request.Query, "status"));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("inventory.pick_lists.listed", "Pick lists retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Generates a pick list: takes the stock in FEFO, FIFO or LIFO order, holds it and orders the stops as a walk through the warehouse.
    /// What the warehouse cannot cover comes back in the shortages. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The warehouse, the optional picker and origin document, and the items to pick.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The pick list with its stops.</returns>
    [HttpPost("", Name = "inventory.pick-lists.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<StockPickListDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<GeneratePickListCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = await reader.EnsureTypesAsync(PickListPayload.Generate(body, reader), validator, cancellationToken).ConfigureAwait(false);
        var list = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.pick_lists.created", "Pick list generated successfully", cancellationToken).ConfigureAwait(false);
        return CreatedAtRoute("inventory.pick-lists.show", new { id = list.Id, version = "1" }, ApiResponse.Success(list, message));
    }

    /// <summary>
    /// Gets a pick list with the stops in walking order.
    /// </summary>
    /// <param name="id">The pick list to show.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The pick list.</returns>
    [HttpGet("{id:guid}", Name = "inventory.pick-lists.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<StockPickListDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var list = await mediator.Send(new GetStockPickListQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.pick_lists.retrieved", "Pick list retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(list, message));
    }

    /// <summary>
    /// Cancels a pick list and frees the stock of every stop not yet picked. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The pick list to cancel.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The cancelled pick list.</returns>
    [HttpPost("{id:guid}/cancel", Name = "inventory.pick-lists.cancel")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<StockPickListDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Cancel(Guid id, CancellationToken cancellationToken)
    {
        var list = await mediator.Send(new CancelPickListCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.pick_lists.cancelled", "Pick list cancelled successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(list, message));
    }

    /// <summary>
    /// Confirms a stop with the quantity really picked: the stock moves to the destination bin, or leaves stock when none is given, and a
    /// smaller quantity marks the stop as shorted. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The pick list.</param>
    /// <param name="lineId">The stop to confirm.</param>
    /// <param name="body">The quantity and the optional destination bin.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The confirmed stop.</returns>
    [HttpPost("{id:guid}/lines/{lineId:guid}/confirm", Name = "inventory.pick-lists.lines.confirm")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<StockPickLineDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ConfirmLine(Guid id, Guid lineId, [FromBody] JsonElement body, [FromServices] IValidator<ConfirmPickLineCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = await reader.EnsureTypesAsync(PickListPayload.Confirm(body, reader, id, lineId), validator, cancellationToken).ConfigureAwait(false);
        var line = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.pick_lists.line_confirmed", "Pick line confirmed successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(line, message));
    }

    /// <summary>
    /// Gets the next pending stop of a guided pick, with its bin and lot barcodes; the stop is null when the list is done.
    /// </summary>
    /// <param name="id">The pick list.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The remaining stops and the next one.</returns>
    [HttpGet("{id:guid}/next-stop", Name = "inventory.pick-lists.next-stop")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<PickNextStopDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> NextStop(Guid id, CancellationToken cancellationToken)
    {
        var stop = await mediator.Send(new GetPickNextStopQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.pick_lists.next_stop", "Next pick stop retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(stop, message));
    }
}
