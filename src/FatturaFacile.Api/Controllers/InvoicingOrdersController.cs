// <copyright file="InvoicingOrdersController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Invoicing;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Sales;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Application.Sales.Orders;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Sales orders of the invoicing module (Laravel "SalesOrderController", "api/v1/invoicing/orders"): list, creation, show,
/// approval, cancellation and reservation reuse the handlers of "sales/orders" (approval is the order approval of the
/// sales managers), and the billing of the orders beyond "one order, one invoice" (Laravel "OrderBillingController").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/invoicing/orders")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class InvoicingOrdersController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Lists the sales orders ("status" filter, grid protocol, "per_page" up to 200), newest document date first (the same
    /// list as "sales/orders").
    /// </summary>
    /// <param name="status">The exact status filter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    [HttpGet("", Name = "invoicing.orders.index")]
    [ModuleAccess(SalesOrdersController.Module)]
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
    [HttpPost("", Name = "invoicing.orders.store")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SalesOrderDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<SaveSalesOrderCommand> validator, CancellationToken cancellationToken)
    {
        var payload = SalesOrderPayload.Parse(body);
        var order = await mediator.Send(await payload.EnsureTypesAsync(payload.ToCommand(id: null), validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.messages.order_created", "Order created successfully", cancellationToken).ConfigureAwait(false);
        return CreatedAtRoute("invoicing.orders.show", new { id = order.Id, version = "1" }, ApiResponse.Success(order, message));
    }

    /// <summary>
    /// Gets a sales order with its contact summary and its lines.
    /// </summary>
    /// <param name="id">The order identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The order.</returns>
    [HttpGet("{id:guid}", Name = "invoicing.orders.show")]
    [ModuleAccess(SalesOrdersController.Module)]
    [ProducesResponseType<ApiResponse<SalesOrderDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var order = await mediator.Send(new GetSalesOrderQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.messages.order_retrieved", "Order retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(order, message));
    }

    /// <summary>
    /// Approves a sales order internally (sales managers only, 403); the order state machine must allow it (422 on "status").
    /// </summary>
    /// <param name="id">The order identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The approved order.</returns>
    [HttpPost("{id:guid}/approve", Name = "invoicing.orders.approve")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SalesOrderDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Approve(Guid id, CancellationToken cancellationToken)
    {
        var order = await mediator.Send(new ApproveSalesOrderCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("invoicing.messages.order_approved", "Order approved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(order, message));
    }

    /// <summary>
    /// Cancels an open sales order; the optional "reason" (at most 500 characters) defaults to "Cancelled by user" and is kept
    /// in the notes.
    /// </summary>
    /// <param name="id">The order identifier.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="body">The optional reason of the cancellation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The cancelled order.</returns>
    [HttpPost("{id:guid}/cancel", Name = "invoicing.orders.cancel")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SalesOrderDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Cancel(
        Guid id,
        [FromServices] IValidator<CancelSalesOrderCommand> validator,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body = null,
        CancellationToken cancellationToken = default)
    {
        var payload = InvoicingOrderCancellationPayload.Parse(JsonBody.OrEmpty(body));
        var order = await mediator.Send(await payload.EnsureTypesAsync(id, validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.messages.order_cancelled", "Order cancelled", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(order, message));
    }

    /// <summary>
    /// Reserves the stock of the open lines of an order. Warehouses and inventory are not ported yet: a closed order is
    /// refused (422 on "status") and an open one answers 422 on "warehouse_id", like a company without a warehouse; the
    /// stock effects stay deferred.
    /// </summary>
    /// <param name="id">The order identifier.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="body">The optional warehouse.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The order with the reservation.</returns>
    [HttpPost("{id:guid}/reserve", Name = "invoicing.orders.reserve")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SalesOrderDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Reserve(
        Guid id,
        [FromServices] IValidator<ReserveSalesOrderCommand> validator,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body = null,
        CancellationToken cancellationToken = default)
    {
        var payload = SalesOrderReservationPayload.Parse(JsonBody.OrEmpty(body));
        var order = await mediator.Send(await payload.EnsureTypesAsync(payload.ToCommand(id), validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.messages.order_reserved", "Order stock reserved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(order, message));
    }

    /// <summary>
    /// Issues a down-payment invoice for a percentage of the net total of the order or for a fixed net amount, split over its VAT
    /// rates; the down payments of an order never exceed its net total (422).
    /// </summary>
    /// <param name="orderId">The order identifier.</param>
    /// <param name="body">The percentage or amount, and the overrides.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The issued down-payment invoice.</returns>
    [HttpPost("{orderId:guid}/down-payment-invoices", Name = "invoicing.orders.down-payment-invoices")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<InvoiceDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> DownPayment(Guid orderId, [FromBody] JsonElement body, [FromServices] IValidator<BillDownPaymentCommand> validator, CancellationToken cancellationToken)
    {
        var payload = BillDownPaymentPayload.Parse(body);
        var invoice = await mediator.Send(await payload.EnsureTypesAsync(orderId, validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("invoicing.messages.down_payment_invoiced", "Down-payment invoice created", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(invoice, message));
    }
}
