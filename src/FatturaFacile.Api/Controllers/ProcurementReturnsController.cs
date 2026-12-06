// <copyright file="ProcurementReturnsController.cs" company="Fattura Facile">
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
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The purchase returns of the active tenant (Laravel "PurchaseReturnController" index and show and
/// "ProcurementOperationsController" credit note, module "procurement"): the returns are created through the purchase order
/// route "returns".
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(ProcurementModule.Route + "/returns")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ProcurementReturnsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Lists the purchase returns with their lines, latest return date first (the grid protocol).
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    [HttpGet("", Name = "procurement.returns.index")]
    [ModuleAccess(ProcurementModule.Code)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(ProcurementHttp.ReadReturns(Request.Query), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.purchase_returns_retrieved", "Purchase returns retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ProcurementHttp.Envelope(result, message));
    }

    /// <summary>
    /// Gets a purchase return with its lines.
    /// </summary>
    /// <param name="id">The return.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The requested return.</returns>
    [HttpGet("{id:guid}", Name = "procurement.returns.show")]
    [ModuleAccess(ProcurementModule.Code)]
    [ProducesResponseType<ApiResponse<PurchaseReturnDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var purchaseReturn = await mediator.Send(new GetPurchaseReturnQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.purchase_return_retrieved", "Purchase return retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(purchaseReturn, message));
    }

    /// <summary>
    /// Links the credit note of the supplier (a received TD04 document of the same supplier, or only its reference) to a
    /// return that waits for credit; the return becomes credited. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The return.</param>
    /// <param name="body">The optional "passive_invoice_id" and "credit_note_reference" (at least one is required).</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The credited return with its lines.</returns>
    [HttpPost("{id:guid}/credit-note", Name = "procurement.returns.credit-note")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PurchaseReturnDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> CreditNote(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<RecordReturnCreditNoteCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ReturnCreditNotePayload.Parse(body ?? default).EnsureAsync(id, validator, cancellationToken).ConfigureAwait(false);
        var purchaseReturn = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.purchase_return_credit_note_recorded", "Credit note recorded successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(purchaseReturn, message));
    }
}
