// <copyright file="SalesOrdersController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Sales;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Sales.DeliveryNotes;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Application.Sales.Orders;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Customer sales orders of the active tenant (Laravel "SalesOrderController" and "SalesOrderFulfillmentController",
/// module "invoicing"): numbered on the gapless order series, with lines and totals, confirmation, cancellation and
/// shipping through delivery notes and invoicing (the invoice of the order and its down-payment invoices), and the
/// availability and reservation endpoints, which are documented stubs until warehouses are migrated.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/sales/orders")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class SalesOrdersController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// The module guarding the sales orders.
    /// </summary>
    public const string Module = "invoicing";

    /// <summary>
    /// Lists the sales orders ("status" filter, grid protocol, "per_page" up to 200), newest document date first.
    /// </summary>
    /// <param name="status">The exact status filter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    [HttpGet("", Name = "sales.orders.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SalesOrderDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index([FromQuery] string? status, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListSalesOrdersQuery(GridRequestReader.Read(Request.Query), status), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("sales.messages.orders_list", "Orders retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Creates a sales order with its lines. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The order fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created order.</returns>
    [HttpPost("", Name = "sales.orders.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SalesOrderDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<SaveSalesOrderCommand> validator, CancellationToken cancellationToken)
    {
        var payload = SalesOrderPayload.Parse(body);
        var order = await mediator.Send(await payload.EnsureTypesAsync(payload.ToCommand(id: null), validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.messages.order_created", "Order created successfully", cancellationToken).ConfigureAwait(false);
        return CreatedAtRoute("sales.orders.show", new { id = order.Id, version = "1" }, ApiResponse.Success(order, message));
    }

    /// <summary>
    /// Gets a sales order with its contact summary and its lines.
    /// </summary>
    /// <param name="id">The order identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The order.</returns>
    [HttpGet("{id:guid}", Name = "sales.orders.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<SalesOrderDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var order = await mediator.Send(new GetSalesOrderQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.messages.order_retrieved", "Order retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(order, message));
    }

    /// <summary>
    /// Updates the supplied fields of a sales order; supplied lines replace the stored ones and the totals are
    /// recomputed.
    /// </summary>
    /// <param name="id">The order identifier.</param>
    /// <param name="body">The fields to change.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated order.</returns>
    [HttpPut("{id:guid}", Name = "sales.orders.update")]
    [HttpPatch("{id:guid}")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SalesOrderDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SaveSalesOrderCommand> validator, CancellationToken cancellationToken)
    {
        var payload = SalesOrderPayload.Parse(body);
        var order = await mediator.Send(await payload.EnsureTypesAsync(payload.ToCommand(id), validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.messages.order_updated", "Order updated successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(order, message));
    }

    /// <summary>
    /// Deletes a sales order; an order with delivered or invoiced quantities cannot be deleted.
    /// </summary>
    /// <param name="id">The order identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An envelope without data.</returns>
    [HttpDelete("{id:guid}", Name = "sales.orders.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteSalesOrderCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.messages.order_deleted", "Order deleted successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }

    /// <summary>
    /// Confirms a sales order; an order on hold cannot be confirmed.
    /// </summary>
    /// <param name="id">The order identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The confirmed order.</returns>
    [HttpPost("{id:guid}/confirm", Name = "sales.orders.confirm")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SalesOrderDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Confirm(Guid id, CancellationToken cancellationToken)
    {
        var order = await mediator.Send(new ConfirmSalesOrderCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.messages.order_confirmed", "Order confirmed", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(order, message));
    }

    /// <summary>
    /// Cancels an open sales order and keeps the reason in its notes.
    /// </summary>
    /// <param name="id">The order identifier.</param>
    /// <param name="body">The reason of the cancellation.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The cancelled order.</returns>
    [HttpPost("{id:guid}/cancel", Name = "sales.orders.cancel")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SalesOrderDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Cancel(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<CancelSalesOrderCommand> validator, CancellationToken cancellationToken)
    {
        var payload = SalesOrderCancellationPayload.Parse(body);
        var order = await mediator.Send(await payload.EnsureTypesAsync(payload.ToCommand(id), validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.messages.order_cancelled", "Order cancelled", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(order, message));
    }

    /// <summary>
    /// Ships an order: creates and issues a delivery note with the requested quantities (order line to quantity) or with
    /// every open quantity; the delivered quantities of the lines and the status of the order follow.
    /// </summary>
    /// <param name="id">The order identifier.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="body">The quantities and the transport data (optional).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created delivery note.</returns>
    [HttpPost("{id:guid}/delivery-notes", Name = "sales.orders.delivery-notes.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DeliveryNoteDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> CreateDeliveryNote(
        Guid id,
        [FromServices] IValidator<ConvertSalesOrderToDeliveryNoteCommand> validator,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement body = default,
        CancellationToken cancellationToken = default)
    {
        var payload = SalesOrderDeliveryNotePayload.Parse(body);
        var note = await mediator.Send(await payload.EnsureTypesAsync(payload.ToCommand(id), validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.messages.order_delivery_note", "Delivery note created", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(note, message));
    }

    /// <summary>
    /// Invoices what is left to invoice on an order and deducts its down payments; an order that is cancelled, rejected or
    /// already invoiced in full is refused (422).
    /// </summary>
    /// <param name="id">The order identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The issued invoice.</returns>
    [HttpPost("{id:guid}/invoice", Name = "sales.orders.invoice")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<InvoiceDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> CreateInvoice(Guid id, CancellationToken cancellationToken)
    {
        var invoice = await mediator.Send(new InvoiceSalesOrderCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.messages.order_invoiced", "Invoice created from order", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(invoice, message));
    }

    /// <summary>
    /// Issues a down-payment invoice for a percentage of the net total of the order, split over its VAT rates; the down
    /// payments of an order never exceed its net total (422).
    /// </summary>
    /// <param name="id">The order identifier.</param>
    /// <param name="body">The percentage.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The issued down-payment invoice.</returns>
    [HttpPost("{id:guid}/deposit-invoice", Name = "sales.orders.deposit-invoice")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<InvoiceDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> CreateDepositInvoice(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<DepositInvoiceCommand> validator, CancellationToken cancellationToken)
    {
        var payload = DepositInvoicePayload.Parse(body);
        var invoice = await mediator.Send(await payload.EnsureTypesAsync(payload.ToCommand(id), validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.messages.deposit_invoiced", "Deposit invoice created", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(invoice, message));
    }

    /// <summary>
    /// Gets the availability to promise of the lines of an order. Warehouses and inventory tracking are not ported yet: a
    /// warehouse cannot be named (422) and every line is available for its open quantity.
    /// </summary>
    /// <param name="id">The order identifier.</param>
    /// <param name="warehouseId">The warehouse to check against (refused until warehouses are ported).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The availability of each line.</returns>
    [HttpGet("{id:guid}/availability", Name = "sales.orders.availability")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<SalesOrderAvailabilityDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Availability(Guid id, [FromQuery(Name = "warehouse_id")] string? warehouseId, CancellationToken cancellationToken)
    {
        var query = new GetSalesOrderAvailabilityQuery(id)
        {
            WarehouseId = QueryGuids.Read(warehouseId) is { } warehouse ? new Optional<Guid?>(warehouse) : default,
        };
        var availability = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.messages.order_availability", "Order availability calculated", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(availability, message));
    }

    /// <summary>
    /// Reserves the stock of the open lines of an order. Warehouses and inventory are not ported yet: a closed order is
    /// refused (422 on "status") and an open one answers 422 on "warehouse_id", like a company without a warehouse.
    /// </summary>
    /// <param name="id">The order identifier.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="body">The optional warehouse.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The order with the reservation.</returns>
    [HttpPost("{id:guid}/reserve", Name = "sales.orders.reserve")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SalesOrderDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Reserve(
        Guid id,
        [FromServices] IValidator<ReserveSalesOrderCommand> validator,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement body = default,
        CancellationToken cancellationToken = default)
    {
        var payload = SalesOrderReservationPayload.Parse(body);
        var order = await mediator.Send(await payload.EnsureTypesAsync(payload.ToCommand(id), validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.messages.order_reserved", "Order stock reserved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(order, message));
    }
}
