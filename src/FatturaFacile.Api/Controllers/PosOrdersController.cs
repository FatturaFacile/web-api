// <copyright file="PosOrdersController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.PointOfSale;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Till sales: checkout, offline synchronisation, parked carts and receipts.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/pos-terminal")]
[Produces("application/json")]
[Authorize]
[RequireTenantContext]
[ModuleAccess(PosModule.Name)]
public sealed class PosOrdersController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the orders, newest first.</summary>
    /// <param name="posSessionId">The shift filter.</param>
    /// <param name="status">The status filter.</param>
    /// <param name="page">The page.</param>
    /// <param name="perPage">The page size.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("orders", Name = "api.v1.pos-terminal.orders.index")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PosOrderDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index([FromQuery(Name = "pos_session_id")] Guid? posSessionId, [FromQuery] string? status, [FromQuery] int? page, [FromQuery(Name = "per_page")] int? perPage, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListPosOrdersQuery(posSessionId, status, page, perPage), cancellationToken).ConfigureAwait(false);
        var message = await ListedAsync(cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result, message));
    }

    /// <summary>Checks a cart out, once per client key (200 when already completed).</summary>
    /// <param name="body">The cart and its payments.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("orders/complete", Name = "api.v1.pos-terminal.orders.complete")]
    [ModuleAccess(PosModule.Name, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PosOrderDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiResponse<PosOrderDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Complete([FromBody] CompletePosOrderCommand body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(body, cancellationToken).ConfigureAwait(false);
        var message = result.Created
            ? await messages.TranslateAsync("pos_terminal.order_completed", "Sale completed.", cancellationToken).ConfigureAwait(false)
            : await messages.TranslateAsync("pos_terminal.order_already_completed", "Sale already completed.", cancellationToken).ConfigureAwait(false);
        return StatusCode(result.Created ? StatusCodes.Status201Created : StatusCodes.Status200OK, ApiResponse.Success(result.Order, message));
    }

    /// <summary>Replays what a till queued while offline; a refused item does not fail the batch.</summary>
    /// <param name="body">The sales and drawer movements.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("orders/sync", Name = "api.v1.pos-terminal.orders.sync")]
    [ModuleAccess(PosModule.Name, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PosSyncResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Sync([FromBody] SyncPosOrdersCommand body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(body, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("pos_terminal.sync_completed", "Synchronisation completed.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Parks a cart without payment or stock movement.</summary>
    /// <param name="body">The cart.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("orders/park", Name = "api.v1.pos-terminal.orders.park")]
    [ModuleAccess(PosModule.Name, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PosOrderDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Park([FromBody] ParkPosOrderCommand body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(body, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("pos_terminal.order_parked", "Cart parked.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    /// <summary>Shows an order.</summary>
    /// <param name="id">The order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("orders/{id:guid}", Name = "api.v1.pos-terminal.orders.show")]
    [ProducesResponseType<ApiResponse<PosOrderDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetPosOrderQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await ListedAsync(cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>The print payload of an order.</summary>
    /// <param name="id">The order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("orders/{id:guid}/receipt", Name = "api.v1.pos-terminal.orders.receipt")]
    [ProducesResponseType<ApiResponse<PosReceiptDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Receipt(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetPosReceiptQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await ListedAsync(cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Discards an open cart; a completed sale cannot be deleted.</summary>
    /// <param name="id">The order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpDelete("orders/{id:guid}", Name = "api.v1.pos-terminal.orders.destroy")]
    [ModuleAccess(PosModule.Name, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        await mediator.Send(new DiscardPosOrderCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("pos_terminal.order_discarded", "Cart discarded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object?>(data: null, message));
    }

    /// <summary>The parked carts of a shift, oldest first.</summary>
    /// <param name="id">The shift.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("sessions/{id:guid}/parked-orders", Name = "api.v1.pos-terminal.sessions.parked-orders")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PosOrderDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Parked(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListParkedPosOrdersQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await ListedAsync(cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private Task<string> ListedAsync(CancellationToken cancellationToken) =>
        messages.TranslateAsync("pos_terminal.listed", "POS data retrieved.", cancellationToken);
}
