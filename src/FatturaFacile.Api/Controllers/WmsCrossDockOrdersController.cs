// <copyright file="WmsCrossDockOrdersController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.Wms;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Wms.CrossDocks;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The cross-dock orders of the company, module "wms" (Laravel "CrossDockController").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/wms/cross-dock-orders")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class WmsCrossDockOrdersController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the orders with their lines, latest first.</summary>
    /// <param name="filters">The filters.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of orders, or the distinct values of a column.</returns>
    [HttpGet("", Name = "wms.cross-dock-orders.index")]
    [ModuleAccess(WmsModule.Key)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CrossDockOrderDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Index([FromQuery] CrossDockFilterQuery filters, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(filters);
        return ListAsync(filters, cancellationToken);
    }

    /// <summary>Creates an order. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The order.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the order.</returns>
    [HttpPost("", Name = "wms.cross-dock-orders.store")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CrossDockOrderDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateCrossDockOrderCommand> validator, CancellationToken cancellationToken)
    {
        var command = await WmsCrossDockPayload.CreateAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var order = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.cross_dock_created", "Cross-dock order created successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(order, message));
    }

    /// <summary>Shows an order.</summary>
    /// <param name="id">The order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}", Name = "wms.cross-dock-orders.show")]
    [ModuleAccess(WmsModule.Key)]
    [ProducesResponseType<ApiResponse<CrossDockOrderDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<IActionResult> Show(Guid id, CancellationToken cancellationToken) =>
        RespondAsync(new GetCrossDockOrderQuery(id), "wms.messages.cross_dock_retrieved", "Cross-dock order retrieved", cancellationToken);

    /// <summary>Changes a planned order.</summary>
    /// <param name="id">The order.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("{id:guid}", Name = "wms.cross-dock-orders.update")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CrossDockOrderDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateCrossDockOrderCommand> validator, CancellationToken cancellationToken)
    {
        var command = await WmsCrossDockPayload.UpdateAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        return await RespondAsync(command, "wms.messages.cross_dock_updated", "Cross-dock order updated successfully", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Deletes a planned or cancelled order.</summary>
    /// <param name="id">The order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>204.</returns>
    [HttpDelete("{id:guid}", Name = "wms.cross-dock-orders.destroy")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteCrossDockOrderCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Records the inbound goods; without lines the whole inbound quantity is received.</summary>
    /// <param name="id">The order.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/receive", Name = "wms.cross-dock-orders.receive")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CrossDockOrderDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Receive(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<ReceiveCrossDockOrderCommand> validator, CancellationToken cancellationToken)
    {
        var command = body is { ValueKind: JsonValueKind.Object } payload
            ? await WmsCrossDockPayload.ReceiveAsync(id, payload, validator, cancellationToken).ConfigureAwait(false)
            : new ReceiveCrossDockOrderCommand(id);
        return await RespondAsync(command, "wms.messages.cross_dock_received", "Goods received", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Matches quantities to the outbound side.</summary>
    /// <param name="id">The order.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/allocate", Name = "wms.cross-dock-orders.allocate")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CrossDockOrderDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Allocate(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<AllocateCrossDockOrderCommand> validator, CancellationToken cancellationToken)
    {
        var command = await WmsCrossDockPayload.AllocateAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        return await RespondAsync(command, "wms.messages.cross_dock_allocated", "Goods allocated", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Re-runs the ADR check of an order.</summary>
    /// <param name="id">The order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/adr-check", Name = "wms.cross-dock-orders.adr-check")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CrossDockOrderDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<IActionResult> AdrCheck(Guid id, CancellationToken cancellationToken) =>
        RespondAsync(new CheckCrossDockAdrCommand(id), "wms.messages.cross_dock_adr_checked", "ADR check done", cancellationToken);

    /// <summary>Ships a received order.</summary>
    /// <param name="id">The order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/ship", Name = "wms.cross-dock-orders.ship")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CrossDockOrderDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Ship(Guid id, CancellationToken cancellationToken) =>
        RespondAsync(new ShipCrossDockOrderCommand(id), "wms.messages.cross_dock_shipped", "Order shipped", cancellationToken);

    /// <summary>Cancels a planned or received order.</summary>
    /// <param name="id">The order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/cancel", Name = "wms.cross-dock-orders.cancel")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CrossDockOrderDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Cancel(Guid id, CancellationToken cancellationToken) =>
        RespondAsync(new CancelCrossDockOrderCommand(id), "wms.messages.cross_dock_cancelled", "Order cancelled", cancellationToken);

    private async Task<IActionResult> RespondAsync(IRequest<CrossDockOrderDto> request, string key, string fallback, CancellationToken cancellationToken)
    {
        var order = await mediator.Send(request, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync(key, fallback, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(order, message));
    }

    private async Task<IActionResult> ListAsync(CrossDockFilterQuery filters, CancellationToken cancellationToken)
    {
        var query = new ListCrossDockOrdersQuery(GridRequestReader.Read(Request.Query), filters.WarehouseId, filters.Status, filters.Search);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("wms.messages.cross_docks_retrieved", "Cross-dock orders", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }
}
