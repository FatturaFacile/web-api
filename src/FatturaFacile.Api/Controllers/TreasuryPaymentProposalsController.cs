// <copyright file="TreasuryPaymentProposalsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.Treasury;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Treasury.PaymentProposals;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The payment proposals, module "treasury" (Laravel "PaymentProposalController"): the supplier invoices to pay, prepared by one person
/// and approved or rejected by another.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/treasury/payment-proposals")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class TreasuryPaymentProposalsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The module that guards the endpoints.</summary>
    public const string Module = TreasuryMovementsController.Module;

    /// <summary>Lists the payment proposals, the latest first, without their invoices.</summary>
    /// <param name="status">The status to keep (draft, converted or rejected).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of proposals, or the distinct values of a column.</returns>
    [HttpGet("", Name = "treasury.payment-proposals.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PaymentProposalDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index([FromQuery(Name = "status")] string? status, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListPaymentProposalsQuery(GridRequestReader.Read(Request.Query), status), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("treasury.messages.payment_proposals_retrieved", "Payment proposals", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Prepares a payment proposal: the open supplier invoices in the currency of the bank account that fall due by "due_until", or whose
    /// early payment discount is open on the execution day. The invoices left out (a supplier without an IBAN) come back in "meta.excluded".
    /// Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The proposal.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the proposal and its invoices.</returns>
    [HttpPost("", Name = "treasury.payment-proposals.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PaymentProposalDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreatePaymentProposalCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TreasuryPayload.CreatePaymentProposalAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.payment_proposal_prepared", "Payment proposal prepared", cancellationToken).ConfigureAwait(false);
        var meta = new Dictionary<string, object?>(StringComparer.Ordinal) { ["excluded"] = result.Excluded };
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result.Proposal, message, meta));
    }

    /// <summary>Shows a payment proposal with its invoices.</summary>
    /// <param name="id">The proposal.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The proposal with its invoices.</returns>
    [HttpGet("{id:guid}", Name = "treasury.payment-proposals.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<PaymentProposalDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var proposal = await mediator.Send(new GetPaymentProposalQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.payment_proposal_retrieved", "Payment proposal", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(proposal, message));
    }

    /// <summary>
    /// Approves a draft payment proposal. Its author cannot approve it (segregation of duties); every invoice must still be open for the
    /// amount proposed, payable and have an IBAN, and every supplier must pass the compliance gate. Send an "Idempotency-Key" header to
    /// make retries safe.
    /// </summary>
    /// <param name="id">The proposal.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The proposal, converted.</returns>
    [HttpPost("{id:guid}/approve", Name = "treasury.payment-proposals.approve")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PaymentProposalDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Approve(Guid id, CancellationToken cancellationToken)
    {
        var proposal = await mediator.Send(new ApprovePaymentProposalCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.payment_proposal_approved", "Payment proposal approved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(proposal, message));
    }

    /// <summary>Rejects a draft payment proposal, with a reason; its invoices can be proposed again.</summary>
    /// <param name="id">The proposal.</param>
    /// <param name="body">The reason.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The proposal, rejected.</returns>
    [HttpPost("{id:guid}/reject", Name = "treasury.payment-proposals.reject")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PaymentProposalDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Reject(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<RejectPaymentProposalCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TreasuryPayload.RejectPaymentProposalAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var proposal = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.payment_proposal_rejected", "Payment proposal rejected", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(proposal, message));
    }
}
