// <copyright file="DownPaymentSettlementController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.DownPayments;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.DownPayments.Common;
using FatturaFacile.Application.DownPayments.Settlement;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The settlement of a chain, module "down_payments" (Laravel "FinalSettlementController" and "AdvanceCreditNoteController"): the final
/// invoice that deducts the advances, the credit notes against advances and the confirmation of pro-forma requests.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/down-payment-chains/{id:guid}")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class DownPaymentSettlementController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Previews the final settlement invoice: the supply, the deductions of the advances and what remains to pay.</summary>
    /// <param name="id">The chain.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The preview.</returns>
    [HttpPost("preview-final-settlement", Name = "down-payment-chains.preview-final-settlement")]
    [ModuleAccess(DownPaymentChainsController.Module)]
    [ProducesResponseType<ApiResponse<FinalSettlementPreviewDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> PreviewFinalSettlement(Guid id, CancellationToken cancellationToken)
    {
        var preview = await mediator.Send(new PreviewFinalSettlementQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("down_payments.messages.previewed", "Final settlement previewed", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(preview, message));
    }

    /// <summary>Issues the final settlement invoice and closes the chain. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The chain.</param>
    /// <param name="body">The dates, the payment method and the deposits to impute, all optional.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The invoice and the chain with its graph.</returns>
    [HttpPost("generate-final-settlement", Name = "down-payment-chains.generate-final-settlement")]
    [ModuleAccess(DownPaymentChainsController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<FinalSettlementResultDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> GenerateFinalSettlement(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<GenerateFinalSettlementCommand> validator, CancellationToken cancellationToken)
    {
        var command = await DownPaymentsPayload.FinalSettlementAsync(id, JsonBody.OrEmpty(body), validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("down_payments.messages.settled", "Final settlement issued", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Previews a credit note against an advance invoice, without saving anything.</summary>
    /// <param name="id">The chain.</param>
    /// <param name="linkId">The link of the advance invoice.</param>
    /// <param name="body">The mode, the amount or the lines, the date and the reason.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The preview of the credit note.</returns>
    [HttpPost("links/{linkId:guid}/credit-note/preview", Name = "down-payment-chains.links.credit-note.preview")]
    [ModuleAccess(DownPaymentChainsController.Module)]
    [ProducesResponseType<ApiResponse<CreditNotePreviewDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> PreviewCreditNote(Guid id, Guid linkId, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<PreviewAdvanceCreditNoteQuery> validator, CancellationToken cancellationToken)
    {
        var query = await DownPaymentsPayload.PreviewCreditNoteAsync(id, linkId, JsonBody.OrEmpty(body), validator, cancellationToken).ConfigureAwait(false);
        var preview = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("down_payments.messages.previewed", "Credit note previewed", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(preview, message));
    }

    /// <summary>Issues a credit note against an advance invoice. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The chain.</param>
    /// <param name="linkId">The link of the advance invoice.</param>
    /// <param name="body">The mode, the amount or the lines, the date and the reason.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The credit note and the chain with its graph.</returns>
    [HttpPost("links/{linkId:guid}/credit-note", Name = "down-payment-chains.links.credit-note.store")]
    [ModuleAccess(DownPaymentChainsController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CreditNoteResultDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> IssueCreditNote(Guid id, Guid linkId, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<IssueAdvanceCreditNoteCommand> validator, CancellationToken cancellationToken)
    {
        var command = await DownPaymentsPayload.IssueCreditNoteAsync(id, linkId, JsonBody.OrEmpty(body), validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("down_payments.messages.credit_note_issued", "Credit note issued", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>
    /// Confirms the payment of a pro-forma request: it becomes the advance invoice and the collection is recorded. Send an
    /// "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The chain.</param>
    /// <param name="linkId">The link of the pro-forma request.</param>
    /// <param name="body">The day, the reference, the payment method and the account.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The chain with its graph.</returns>
    [HttpPost("proforma/{linkId:guid}/confirm-payment", Name = "down-payment-chains.proforma.confirm-payment")]
    [ModuleAccess(DownPaymentChainsController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ChainDetailDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ConfirmProforma(Guid id, Guid linkId, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<ConfirmProformaPaymentCommand> validator, CancellationToken cancellationToken)
    {
        var command = await DownPaymentsPayload.ConfirmProformaAsync(id, linkId, JsonBody.OrEmpty(body), validator, cancellationToken).ConfigureAwait(false);
        var chain = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("down_payments.messages.proforma_converted", "Pro-forma converted", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(chain, message));
    }
}
