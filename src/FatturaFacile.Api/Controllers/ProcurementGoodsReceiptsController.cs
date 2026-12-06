// <copyright file="ProcurementGoodsReceiptsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Procurement;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Procurement.Fulfilment;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The goods receipt notes of the active tenant (Laravel "PurchaseReceiptController" index and show and
/// "ProcurementOperationsController" inspect, module "procurement"): the receipts are created through the purchase order
/// route "goods-receipt".
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(ProcurementModule.Route + "/goods-receipts")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ProcurementGoodsReceiptsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Lists the goods receipts with their lines, latest received first (the "purchase_order_id" filter and the grid protocol).
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    [HttpGet("", Name = "procurement.receipts.index")]
    [ModuleAccess(ProcurementModule.Code)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(ProcurementHttp.ReadReceipts(Request.Query), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.goods_receipts_retrieved", "Goods receipts retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ProcurementHttp.Envelope(result, message));
    }

    /// <summary>
    /// Gets a goods receipt with its lines.
    /// </summary>
    /// <param name="id">The receipt.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The requested receipt.</returns>
    [HttpGet("{id:guid}", Name = "procurement.receipts.show")]
    [ModuleAccess(ProcurementModule.Code)]
    [ProducesResponseType<ApiResponse<PurchaseReceiptDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var receipt = await mediator.Send(new GetGoodsReceiptQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.goods_receipt_retrieved", "Goods receipt retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(receipt, message));
    }

    /// <summary>
    /// Records the quality inspection of a receipt that waits for it: each result releases a quantity of a line from
    /// quarantine and the line, then the receipt, get their inspection status. Send an "Idempotency-Key" header to make
    /// retries safe.
    /// </summary>
    /// <param name="id">The receipt.</param>
    /// <param name="body">The "results": the receipt line, the released quantity and optional notes of each.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The inspected receipt with its lines.</returns>
    [HttpPost("{id:guid}/inspection", Name = "procurement.receipts.inspection")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PurchaseReceiptDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Inspect(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<InspectGoodsReceiptCommand> validator, CancellationToken cancellationToken)
    {
        var command = await GoodsReceiptInspectionPayload.Parse(body).EnsureAsync(id, validator, cancellationToken).ConfigureAwait(false);
        var receipt = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.goods_receipt_inspected", "Goods receipt inspected successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(receipt, message));
    }
}
