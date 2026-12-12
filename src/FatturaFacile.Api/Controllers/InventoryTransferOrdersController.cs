// <copyright file="InventoryTransferOrdersController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Inventory;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Inventory.Transfers;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The transfer orders of the active tenant (Laravel "TransferOrderController", module "inventory"): stock transfers between warehouses
/// with the stock in transit. An order goes from draft to approved, in transit, received and closed; a draft or approved order can be
/// cancelled.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/inventory/transfer-orders")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class InventoryTransferOrdersController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = InventoryLabelsController.Module;

    /// <summary>
    /// Lists the transfer orders, newest first, with the grid protocol. "status" keeps the orders in a status and "warehouse_id" the
    /// orders that leave from or go to a warehouse.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of orders, or the bare values of a values request.</returns>
    [HttpGet("", Name = "inventory.transfer-orders.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<TransferOrderDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var (warehouse, warehouseRequested) = InventoryQuery.Uuid(Request.Query, "warehouse_id");
        var query = new ListTransferOrdersQuery(GridRequestReader.Read(Request.Query), InventoryQuery.Text(Request.Query, "status"), warehouse, warehouseRequested);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("inventory.transfer_orders.listed", "Transfer orders retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Creates a draft transfer order between two different warehouses. No stock moves until the order is approved and shipped. Send an
    /// "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The warehouses and the lines.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The order with its lines.</returns>
    [HttpPost("", Name = "inventory.transfer-orders.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TransferOrderDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateTransferOrderCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = await reader.EnsureTypesAsync(TransferOrderPayload.Create(body, reader), validator, cancellationToken).ConfigureAwait(false);
        var order = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.transfer_orders.created", "Transfer order created successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(order, message));
    }

    /// <summary>
    /// Gets a transfer order with its lines and the lots shipped for each.
    /// </summary>
    /// <param name="id">The order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The order with its lines.</returns>
    [HttpGet("{id:guid}", Name = "inventory.transfer-orders.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<TransferOrderDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var order = await mediator.Send(new GetTransferOrderQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.transfer_orders.retrieved", "Transfer order retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(order, message));
    }

    /// <summary>
    /// Signs off a draft order: only an approved order can be shipped. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The order with its lines.</returns>
    [HttpPost("{id:guid}/approve", Name = "inventory.transfer-orders.approve")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TransferOrderDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Approve(Guid id, CancellationToken cancellationToken)
    {
        var order = await mediator.Send(new ApproveTransferOrderCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.transfer_orders.approved", "Transfer order approved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(order, message));
    }

    /// <summary>
    /// Closes a fully received order. An order with discrepancies closes with the last resolution instead. Send an "Idempotency-Key"
    /// header to make retries safe.
    /// </summary>
    /// <param name="id">The order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The order with its lines.</returns>
    [HttpPost("{id:guid}/close", Name = "inventory.transfer-orders.close")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TransferOrderDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Close(Guid id, CancellationToken cancellationToken)
    {
        var order = await mediator.Send(new CloseTransferOrderCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.transfer_orders.closed", "Transfer order closed successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(order, message));
    }

    /// <summary>
    /// Ships an approved order: every line leaves the source warehouse, lot by lot with the picking strategy of the item, and waits on
    /// the transit bin of the destination warehouse. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The order with its lines.</returns>
    [HttpPost("{id:guid}/ship", Name = "inventory.transfer-orders.ship")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TransferOrderDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Ship(Guid id, CancellationToken cancellationToken)
    {
        var order = await mediator.Send(new ShipTransferOrderCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.transfer_orders.shipped", "Transfer order shipped successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(order, message));
    }

    /// <summary>
    /// Registers a receipt: the good units of the lines go from the transit bin to the destination warehouse, the damaged ones stay on
    /// the transit bin for a manager. Without lines everything in transit is received; "final" true declares what did not arrive a
    /// shortage and ends the receipts. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The order.</param>
    /// <param name="body">The lines received; the body may be empty.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The order with its lines.</returns>
    [HttpPost("{id:guid}/receive", Name = "inventory.transfer-orders.receive")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TransferOrderDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Receive(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<ReceiveTransferOrderCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = await reader.EnsureTypesAsync(TransferOrderPayload.Receive(body ?? default, reader, id), validator, cancellationToken).ConfigureAwait(false);
        var order = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.transfer_orders.received", "Transfer order received successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(order, message));
    }

    /// <summary>
    /// Cancels a draft or approved order, which never moved stock. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The order with its lines.</returns>
    [HttpPost("{id:guid}/cancel", Name = "inventory.transfer-orders.cancel")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TransferOrderDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Cancel(Guid id, CancellationToken cancellationToken)
    {
        var order = await mediator.Send(new CancelTransferOrderCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.transfer_orders.cancelled", "Transfer order cancelled successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(order, message));
    }
}
