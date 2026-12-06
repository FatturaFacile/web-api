// <copyright file="ProcurementPurchaseOrdersController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Procurement;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Procurement.PurchaseOrders;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The purchase orders of the procurement module (Laravel "PurchaseOrderController", "PurchaseOrderFulfilmentController" and
/// "ProcurementOperationsController", module "procurement"): the list, the create, show, update and delete of a draft,
/// the approval lifecycle (submit, approve, reject), cancel, send, the overdue list and the pricing preview.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(ProcurementModule.Route + "/purchase-orders")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ProcurementPurchaseOrdersController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Lists the purchase orders with their supplier and lines, newest first (the "status", "supplier_id", "search" and
    /// "sort" filters and the grid protocol).
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    [HttpGet("", Name = "procurement.orders.index")]
    [ModuleAccess(ProcurementModule.Code)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(ProcurementHttp.ReadOrders(Request.Query), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.purchase_orders_retrieved", "Purchase orders retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ProcurementHttp.Envelope(result, message));
    }

    /// <summary>
    /// Creates a draft purchase order with its lines for an active, qualified supplier. Send an "Idempotency-Key" header to
    /// make retries safe.
    /// </summary>
    /// <param name="body">The order fields and lines.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created order.</returns>
    [HttpPost("", Name = "procurement.orders.store")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PurchaseOrderDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateProcurementOrderCommand> validator, CancellationToken cancellationToken)
    {
        var command = await PurchaseOrderPayload.Parse(body).EnsureCreateAsync(validator, cancellationToken).ConfigureAwait(false);
        var order = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.purchase_order_created", "Purchase order created successfully", cancellationToken).ConfigureAwait(false);
        return CreatedAtRoute("procurement.orders.show", new { id = order.Id, version = "1" }, ApiResponse.Success(order, message));
    }

    /// <summary>
    /// Lists the open orders whose delivery date passed with open lines, the longest delay first.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The late orders.</returns>
    [HttpGet("overdue", Name = "procurement.orders.overdue")]
    [ModuleAccess(ProcurementModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<OverduePurchaseOrderDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Overdue(CancellationToken cancellationToken)
    {
        var rows = await mediator.Send(new ListOverdueProcurementOrdersQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.purchase_orders_overdue_retrieved", "Overdue purchase orders retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(rows, message));
    }

    /// <summary>
    /// Prices one order line without saving anything: cascading discounts, tax, base unit conversion and company currency.
    /// </summary>
    /// <param name="body">The quantity, unit price and the optional discounts, factor, rate and tax rate.</param>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The priced line.</returns>
    [HttpPost("pricing-preview", Name = "procurement.orders.pricing-preview")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PurchasePricingPreviewDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> PricingPreview([FromBody] JsonElement body, [FromServices] IValidator<PreviewOrderPricingQuery> validator, CancellationToken cancellationToken)
    {
        var query = await PurchasePricingPayload.Parse(body).EnsureAsync(validator, cancellationToken).ConfigureAwait(false);
        var preview = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.purchase_order_pricing_previewed", "Pricing computed successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(preview, message));
    }

    /// <summary>
    /// Gets a purchase order with its supplier, lines and the requisition lines converted into it.
    /// </summary>
    /// <param name="id">The order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The requested order.</returns>
    [HttpGet("{id:guid}", Name = "procurement.orders.show")]
    [ModuleAccess(ProcurementModule.Code)]
    [ProducesResponseType<ApiResponse<PurchaseOrderDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var order = await mediator.Send(new GetProcurementOrderQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.purchase_order_retrieved", "Purchase order retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(order, message));
    }

    /// <summary>
    /// Changes the fields that were sent of an unlocked draft order; given lines replace the current ones.
    /// </summary>
    /// <param name="id">The order.</param>
    /// <param name="body">The fields to change.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The changed order.</returns>
    [HttpPut("{id:guid}", Name = "procurement.orders.update")]
    [HttpPatch("{id:guid}")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PurchaseOrderDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateProcurementOrderCommand> validator, CancellationToken cancellationToken)
    {
        var command = await PurchaseOrderPayload.Parse(body).EnsureUpdateAsync(id, validator, cancellationToken).ConfigureAwait(false);
        var order = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.purchase_order_updated", "Purchase order updated successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(order, message));
    }

    /// <summary>
    /// Deletes an unlocked draft order (the record is kept as deleted).
    /// </summary>
    /// <param name="id">The order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An envelope without data.</returns>
    [HttpDelete("{id:guid}", Name = "procurement.orders.destroy")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteProcurementOrderCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.purchase_order_deleted", "Purchase order deleted successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }

    /// <summary>
    /// Submits a draft order for approval: it waits for a decision when an approval matrix applies, else it is approved at
    /// once. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The submitted order.</returns>
    [HttpPost("{id:guid}/submit-approval", Name = "procurement.orders.submit-approval")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PurchaseOrderDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SubmitApproval(Guid id, CancellationToken cancellationToken)
    {
        var order = await mediator.Send(new SubmitProcurementOrderCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.purchase_order_submitted", "Purchase order submitted for approval", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(order, message));
    }

    /// <summary>
    /// Approves an order that waits for approval (four-eyes: the creator cannot approve). Send an "Idempotency-Key" header to
    /// make retries safe.
    /// </summary>
    /// <param name="id">The order.</param>
    /// <param name="body">The optional reason, notes and delegate.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The approved order.</returns>
    [HttpPost("{id:guid}/approve", Name = "procurement.orders.approve")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PurchaseOrderDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Approve(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<DecideProcurementOrderCommand> validator, CancellationToken cancellationToken) =>
        DecideAsync(id, approve: true, body, validator, "procurement.messages.purchase_order_approved", "Purchase order approved", cancellationToken);

    /// <summary>
    /// Rejects an order that waits for approval and unlocks it. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The order.</param>
    /// <param name="body">The optional reason, notes and delegate.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rejected order.</returns>
    [HttpPost("{id:guid}/reject", Name = "procurement.orders.reject")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PurchaseOrderDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Reject(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<DecideProcurementOrderCommand> validator, CancellationToken cancellationToken) =>
        DecideAsync(id, approve: false, body, validator, "procurement.messages.purchase_order_rejected", "Purchase order rejected", cancellationToken);

    /// <summary>
    /// Cancels an order before any receipt and releases its budget commitment and agreement consumption. Send an
    /// "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The order.</param>
    /// <param name="body">The optional "reason".</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The cancelled order.</returns>
    [HttpPost("{id:guid}/cancel", Name = "procurement.orders.cancel")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PurchaseOrderDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Cancel(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, CancellationToken cancellationToken)
    {
        var reason = body is { ValueKind: JsonValueKind.Object } json && json.TryGetProperty("reason", out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetString()
            : null;
        var order = await mediator.Send(new CancelProcurementOrderCommand(id, reason), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.purchase_order_cancelled", "Purchase order cancelled successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(order, message));
    }

    /// <summary>
    /// Marks an order as sent to the supplier (the state machine must allow it). Send an "Idempotency-Key" header to make
    /// retries safe.
    /// </summary>
    /// <param name="id">The order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The sent order.</returns>
    [HttpPost("{id:guid}/send", Name = "procurement.orders.send")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PurchaseOrderDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Send(Guid id, CancellationToken cancellationToken)
    {
        var order = await mediator.Send(new SendProcurementOrderCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.purchase_order_sent", "Purchase order sent successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(order, message));
    }

    private async Task<IActionResult> DecideAsync(Guid id, bool approve, JsonElement? body, IValidator<DecideProcurementOrderCommand> validator, string key, string fallback, CancellationToken cancellationToken)
    {
        var command = await PurchaseOrderDecisionPayload.Parse(body ?? default).EnsureAsync(id, approve, validator, cancellationToken).ConfigureAwait(false);
        var order = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync(key, fallback, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(order, message));
    }
}
