// <copyright file="ProcurementPurchaseOrderFulfilmentController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Procurement;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Procurement.Fulfilment;
using FatturaFacile.Application.Procurement.PurchaseOrders;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The fulfilment of the purchase orders of the procurement module (Laravel "PurchaseOrderController" close and reopen,
/// "PurchaseOrderFulfilmentController" and the order-scoped routes of "PurchaseReceiptController" and
/// "PurchaseReturnController", module "procurement"): close and reopen, dispatches, supplier confirmations, reminders, goods
/// receipts and returns.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(ProcurementModule.Route + "/purchase-orders")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ProcurementPurchaseOrderFulfilmentController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Sends the automatic reminders that are due for the overdue orders of the tenant. Send an "Idempotency-Key" header to
    /// make retries safe.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number of reminders sent.</returns>
    [HttpPost("reminders/run", Name = "procurement.orders.reminders.run")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<OrderReminderRunDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> RunReminders(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new RunOrderRemindersCommand(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.purchase_order_reminders_run", "Reminders sent successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>
    /// Closes an order: nothing more will be received against it. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The closed order.</returns>
    [HttpPost("{id:guid}/close", Name = "procurement.orders.close")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PurchaseOrderDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Close(Guid id, CancellationToken cancellationToken)
    {
        var order = await mediator.Send(new CloseProcurementOrderCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.purchase_order_closed", "Purchase order closed successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(order, message));
    }

    /// <summary>
    /// Reopens a closed order: partially received when goods were already received, approved otherwise. Send an
    /// "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The reopened order.</returns>
    [HttpPost("{id:guid}/reopen", Name = "procurement.orders.reopen")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PurchaseOrderDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Reopen(Guid id, CancellationToken cancellationToken)
    {
        var order = await mediator.Send(new ReopenProcurementOrderCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.purchase_order_reopened", "Purchase order reopened successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(order, message));
    }

    /// <summary>
    /// Transmits an approved, sent, confirmed or partially received order to the supplier; the first transmission of an
    /// approved order moves it to sent. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The order.</param>
    /// <param name="body">The channel (pdf, email, edi or peppol) and the recipient.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The transmission.</returns>
    [HttpPost("{id:guid}/dispatch", Name = "procurement.orders.dispatch")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PurchaseOrderDispatchDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Dispatch(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<DispatchProcurementOrderCommand> validator, CancellationToken cancellationToken)
    {
        var command = await PurchaseOrderDispatchPayload.Parse(body).EnsureAsync(id, validator, cancellationToken).ConfigureAwait(false);
        var dispatch = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.purchase_order_dispatched", "Purchase order dispatched successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(dispatch, message));
    }

    /// <summary>
    /// Lists the transmissions of an order, the latest first.
    /// </summary>
    /// <param name="id">The order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The transmissions.</returns>
    [HttpGet("{id:guid}/dispatches", Name = "procurement.orders.dispatches")]
    [ModuleAccess(ProcurementModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PurchaseOrderDispatchDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Dispatches(Guid id, CancellationToken cancellationToken)
    {
        var rows = await mediator.Send(new ListOrderDispatchesQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.purchase_order_dispatches_retrieved", "Dispatches retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(rows, message));
    }

    /// <summary>
    /// Records the order confirmation of the supplier; a confirmation beyond the tolerance waits for a review. Send an
    /// "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The order.</param>
    /// <param name="body">The confirmation number, dates, notes and lines.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The confirmation with its lines.</returns>
    [HttpPost("{id:guid}/confirmations", Name = "procurement.orders.confirmations.store")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PurchaseOrderConfirmationDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreConfirmation(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<RecordOrderConfirmationCommand> validator, CancellationToken cancellationToken)
    {
        var command = await OrderConfirmationPayload.Parse(body).EnsureAsync(id, validator, cancellationToken).ConfigureAwait(false);
        var confirmation = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.purchase_order_confirmation_recorded", "Supplier confirmation recorded successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(confirmation, message));
    }

    /// <summary>
    /// Lists the supplier confirmations of an order with their lines, the latest first.
    /// </summary>
    /// <param name="id">The order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The confirmations.</returns>
    [HttpGet("{id:guid}/confirmations", Name = "procurement.orders.confirmations.index")]
    [ModuleAccess(ProcurementModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PurchaseOrderConfirmationDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Confirmations(Guid id, CancellationToken cancellationToken)
    {
        var rows = await mediator.Send(new ListOrderConfirmationsQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.purchase_order_confirmations_retrieved", "Supplier confirmations retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(rows, message));
    }

    /// <summary>
    /// Approves a confirmation that waited for a review: its quantities and promised dates reach the order and, when asked,
    /// the confirmed prices replace the order prices. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The order.</param>
    /// <param name="confirmationId">The confirmation.</param>
    /// <param name="body">The optional "apply_price" and "notes".</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The approved confirmation.</returns>
    [HttpPost("{id:guid}/confirmations/{confirmationId:guid}/approve", Name = "procurement.orders.confirmations.approve")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PurchaseOrderConfirmationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ApproveConfirmation(Guid id, Guid confirmationId, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<ApproveOrderConfirmationCommand> validator, CancellationToken cancellationToken)
    {
        var command = await OrderConfirmationApprovalPayload.Parse(body ?? default).EnsureAsync(id, confirmationId, validator, cancellationToken).ConfigureAwait(false);
        var confirmation = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.purchase_order_confirmation_approved", "Supplier confirmation approved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(confirmation, message));
    }

    /// <summary>
    /// Rejects a confirmation that waited for a review: the order keeps its dates and prices. Send an "Idempotency-Key"
    /// header to make retries safe.
    /// </summary>
    /// <param name="id">The order.</param>
    /// <param name="confirmationId">The confirmation.</param>
    /// <param name="body">The reason (3 to 2000 characters).</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rejected confirmation.</returns>
    [HttpPost("{id:guid}/confirmations/{confirmationId:guid}/reject", Name = "procurement.orders.confirmations.reject")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PurchaseOrderConfirmationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> RejectConfirmation(Guid id, Guid confirmationId, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<RejectOrderConfirmationCommand> validator, CancellationToken cancellationToken)
    {
        var command = await OrderConfirmationRejectionPayload.Parse(body ?? default).EnsureAsync(id, confirmationId, validator, cancellationToken).ConfigureAwait(false);
        var confirmation = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.purchase_order_confirmation_rejected", "Supplier confirmation rejected", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(confirmation, message));
    }

    /// <summary>
    /// Sends a manual reminder about an overdue order. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The reminder.</returns>
    [HttpPost("{id:guid}/reminders", Name = "procurement.orders.reminders.store")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PurchaseOrderReminderDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Remind(Guid id, CancellationToken cancellationToken)
    {
        var reminder = await mediator.Send(new RemindProcurementOrderCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.purchase_order_reminder_sent", "Reminder sent successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(reminder, message));
    }

    /// <summary>
    /// Lists the reminders sent about an order, the latest first.
    /// </summary>
    /// <param name="id">The order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The reminders.</returns>
    [HttpGet("{id:guid}/reminders", Name = "procurement.orders.reminders.index")]
    [ModuleAccess(ProcurementModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PurchaseOrderReminderDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Reminders(Guid id, CancellationToken cancellationToken)
    {
        var rows = await mediator.Send(new ListOrderRemindersQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.purchase_order_reminders_retrieved", "Reminders retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(rows, message));
    }

    /// <summary>
    /// Receives goods against an approved, sent, confirmed or partially received order (the creator of the order cannot
    /// receive its goods). Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The order.</param>
    /// <param name="body">The delivery note, the received date, the warehouse and the lines.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The goods receipt with its lines.</returns>
    [HttpPost("{id:guid}/goods-receipt", Name = "procurement.orders.goods-receipt")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PurchaseReceiptDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> GoodsReceipt(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<ReceiveProcurementGoodsCommand> validator, CancellationToken cancellationToken)
    {
        var command = await PurchaseReceiptPayload.Parse(body).EnsureAsync(id, validator, cancellationToken).ConfigureAwait(false);
        var receipt = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.purchase_order_goods_received", "Goods received successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(receipt, message));
    }

    /// <summary>
    /// Returns received goods of an order to the supplier. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The order.</param>
    /// <param name="body">The return date and type, the receipt and the lines.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The return with its lines.</returns>
    [HttpPost("{id:guid}/returns", Name = "procurement.orders.returns.store")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PurchaseReturnDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Returns(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<ReturnProcurementGoodsCommand> validator, CancellationToken cancellationToken)
    {
        var command = await PurchaseReturnPayload.Parse(body).EnsureAsync(id, validator, cancellationToken).ConfigureAwait(false);
        var purchaseReturn = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.purchase_order_return_created", "Purchase return created successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(purchaseReturn, message));
    }
}
