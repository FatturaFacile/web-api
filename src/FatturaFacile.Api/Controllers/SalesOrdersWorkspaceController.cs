// <copyright file="SalesOrdersWorkspaceController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Invoicing;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Sales.DeliveryNotes;
using FatturaFacile.Application.Sales.Orders;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The sales orders workspace routes of the invoicing module that are not plain order CRUD (Laravel
/// "SalesOrderWorkspaceController", "/api/v1/sales-orders"): the ATP/CTP check, the backorder monitor, the shipment of an
/// order, the credit release and the replenishment and ATP re-evaluation actions. They reuse the handlers of
/// "sales/orders", "sales/backorders" and the credit holds of the receivables; inventory, purchasing and manufacturing are not
/// ported, so the ATP and replenishment routes are documented stubs (every line is promisable, nothing is ever short).
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/sales-orders")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class SalesOrdersWorkspaceController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Checks the availability to promise of candidate lines before the order is saved: every product counts as a product
    /// without inventory tracking, promisable today for the whole quantity. Nothing is changed.
    /// </summary>
    /// <param name="body">The lines and the optional warehouse.</param>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The ATP/CTP answer of each line.</returns>
    [HttpPost("atp-check", Name = "sales-orders.atp-check")]
    [ModuleAccess(SalesOrdersController.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<AtpCheckResultDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> AtpCheck(
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement body,
        [FromServices] IValidator<CheckSalesOrderAtpQuery> validator,
        CancellationToken cancellationToken)
    {
        var query = await AtpCheckPayload.Parse(body).EnsureTypesAsync(validator, cancellationToken).ConfigureAwait(false);
        var results = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.messages.atp_checked", "ATP check completed", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(results, message));
    }

    /// <summary>
    /// Lists the order lines still to be delivered ("contact_id" and "product_id" filters, grid protocol, "per_page" from 5 to 100).
    /// </summary>
    /// <param name="contactId">Restricts the lines to the orders of a customer.</param>
    /// <param name="productId">Restricts the lines to a product.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    [HttpGet("backorders", Name = "sales-orders.backorders")]
    [ModuleAccess(SalesOrdersController.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<BackorderLineDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Backorders(
        [FromQuery(Name = "contact_id")] string? contactId,
        [FromQuery(Name = "product_id")] string? productId,
        CancellationToken cancellationToken)
    {
        var query = new ListBackordersQuery(GridRequestReader.Read(Request.Query), QueryGuids.Read(contactId), QueryGuids.Read(productId));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("sales.messages.backorders_list", "Backorders retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Ships an order: creates and issues a delivery note with the requested quantities (order line to quantity) or with every
    /// open quantity. The "residual_mode" (keep_open, backorder or cancel_residual) is validated and every mode keeps the
    /// residual open on the line.
    /// </summary>
    /// <param name="id">The order identifier.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="body">The quantities, the residual mode and the transport data (optional).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created delivery note.</returns>
    [HttpPost("{id:guid}/create-ddt", Name = "sales-orders.create-ddt")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DeliveryNoteDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> CreateDdt(
        Guid id,
        [FromServices] IValidator<ConvertSalesOrderToDeliveryNoteCommand> validator,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement body = default,
        CancellationToken cancellationToken = default)
    {
        var command = await SalesOrderShipmentPayload.Parse(body).EnsureTypesAsync(id, validator, cancellationToken).ConfigureAwait(false);
        var note = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.messages.order_delivery_note", "Delivery note created", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(note, message));
    }

    /// <summary>
    /// Credit manager override of an order blocked for credit: releases its credit holds with the justification and confirms
    /// the order (403 for a user who does not manage the credit, 422 when the order is not blocked by credit).
    /// </summary>
    /// <param name="id">The order identifier.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="body">The justification ("notes", 5 to 2000 characters).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The released order.</returns>
    [HttpPost("{id:guid}/credit-release", Name = "sales-orders.credit-release")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SalesOrderDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> CreditRelease(
        Guid id,
        [FromServices] IValidator<ReleaseSalesOrderCreditCommand> validator,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement body = default,
        CancellationToken cancellationToken = default)
    {
        var command = CreditReleasePayload.Parse(body).EnsureTypes(id, validator);
        var order = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.messages.order_credit_released", "Order credit block released", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(order, message));
    }

    /// <summary>
    /// Pegs the open shortages of an order to replenishment requests. Documented stub: no line is ever short without
    /// inventory, so nothing is created and the order is returned as it is.
    /// </summary>
    /// <param name="id">The order identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The order.</returns>
    [HttpPost("{id:guid}/generate-replenishment", Name = "sales-orders.generate-replenishment")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SalesOrderDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GenerateReplenishment(Guid id, CancellationToken cancellationToken)
    {
        var order = await mediator.Send(new GenerateSalesOrderReplenishmentCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.messages.order_replenishment_generated", "Order replenishment generated", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(order, message));
    }

    /// <summary>
    /// Recalculates the ATP/CTP promise of the open lines of an order. Documented stub: every line is promisable and the order
    /// has no ATP columns, so the order is returned as it is.
    /// </summary>
    /// <param name="id">The order identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The order.</returns>
    [HttpPost("{id:guid}/reevaluate-atp", Name = "sales-orders.reevaluate-atp")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SalesOrderDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ReevaluateAtp(Guid id, CancellationToken cancellationToken)
    {
        var order = await mediator.Send(new ReevaluateSalesOrderAtpCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.messages.order_atp_reevaluated", "Order ATP recalculated", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(order, message));
    }
}
