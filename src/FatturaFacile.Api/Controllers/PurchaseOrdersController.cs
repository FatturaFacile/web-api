// <copyright file="PurchaseOrdersController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Purchases;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Purchases.GoodsReceipts;
using FatturaFacile.Application.Purchases.Orders;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Purchase orders of the active tenant (Laravel "PurchaseOrderController" and "PurchasesController", module "procurement"):
/// numbered on the gapless purchase order series, with lines and totals, confirmation, and the goods receipt against the
/// order. The approval workflow, the compliance gates and the stock movement of the receipt are not ported.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/purchases/orders")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class PurchaseOrdersController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// The module guarding the purchases.
    /// </summary>
    public const string Module = "procurement";

    /// <summary>
    /// Lists the purchase orders (grid protocol, "per_page" up to 200), newest document date first.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    [HttpGet("", Name = "purchases.orders.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PurchaseOrderDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListPurchaseOrdersQuery(GridRequestReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("purchases.messages.orders_list", "Purchase orders retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Creates a purchase order with its lines. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The order fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created order.</returns>
    [HttpPost("", Name = "purchases.orders.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PurchaseOrderDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<SavePurchaseOrderCommand> validator, CancellationToken cancellationToken)
    {
        var payload = PurchaseOrderPayload.Parse(body);
        var order = await mediator.Send(await payload.EnsureTypesAsync(payload.ToCommand(id: null), validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("purchases.messages.order_created", "Purchase order created successfully", cancellationToken).ConfigureAwait(false);
        return CreatedAtRoute("purchases.orders.show", new { id = order.Id, version = "1" }, ApiResponse.Success(order, message));
    }

    /// <summary>
    /// Gets a purchase order with its supplier summary and its lines.
    /// </summary>
    /// <param name="id">The order identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The order.</returns>
    [HttpGet("{id:guid}", Name = "purchases.orders.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<PurchaseOrderDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var order = await mediator.Send(new GetPurchaseOrderQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("purchases.messages.order_retrieved", "Purchase order retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(order, message));
    }

    /// <summary>
    /// Updates the supplied fields of a draft or sent purchase order; supplied lines replace the stored ones and the totals
    /// are recomputed.
    /// </summary>
    /// <param name="id">The order identifier.</param>
    /// <param name="body">The fields to change.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated order.</returns>
    [HttpPut("{id:guid}", Name = "purchases.orders.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PurchaseOrderDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SavePurchaseOrderCommand> validator, CancellationToken cancellationToken)
    {
        var payload = PurchaseOrderPayload.Parse(body);
        var order = await mediator.Send(await payload.EnsureTypesAsync(payload.ToCommand(id), validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("purchases.messages.order_updated", "Purchase order updated successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(order, message));
    }

    /// <summary>
    /// Confirms a draft or approved purchase order.
    /// </summary>
    /// <param name="id">The order identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The confirmed order.</returns>
    [HttpPost("{id:guid}/confirm", Name = "purchases.orders.confirm")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PurchaseOrderDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Confirm(Guid id, CancellationToken cancellationToken)
    {
        var order = await mediator.Send(new ConfirmPurchaseOrderCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("purchases.messages.order_confirmed", "Purchase order confirmed", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(order, message));
    }

    /// <summary>
    /// Receives goods against an order: the quantities per line (every open quantity when "lines" is omitted) become a
    /// numbered goods receipt and the order moves to partially received or received.
    /// </summary>
    /// <param name="id">The order identifier.</param>
    /// <param name="body">The quantities, date and notes of the receipt.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The goods receipt.</returns>
    [HttpPost("{id:guid}/receive", Name = "purchases.orders.receive")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<GoodsReceiptDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Receive(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<ReceiveGoodsCommand> validator, CancellationToken cancellationToken)
    {
        var payload = ReceiveGoodsPayload.Parse(body);
        var receipt = await mediator.Send(await payload.EnsureTypesAsync(payload.ToCommand(id), validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("purchases.messages.goods_received", "Goods received successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(receipt, message));
    }
}
