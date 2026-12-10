// <copyright file="QuoteCpqController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Sales;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Sales.Cpq;
using FatturaFacile.Application.Sales.Quotes;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The quote tools of the CPQ module (Laravel "Cpq\QuoteCpqController"), module "invoicing": the quote with its configuration,
/// cost and margin, the what-if simulation, the revision history and comparison, the tiered approval and the PDF preview. The
/// signature links of the same Laravel controller live in <see cref="QuoteSignatureLinksController"/>.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/sales/quotes/{id:guid}")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class QuoteCpqController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Gets the quote with its lines, configuration snapshots and optional lines; cost, labor cost and margin of the lines only
    /// for the roles that see costs.
    /// </summary>
    /// <param name="id">The quote.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The quote with its CPQ data.</returns>
    [HttpGet("cpq", Name = "sales.quotes.cpq")]
    [ModuleAccess(QuotesController.Module)]
    [ProducesResponseType<ApiResponse<QuoteDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var quote = await mediator.Send(new GetQuoteQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.messages.quote_cpq_retrieved", "Quote retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(quote, message));
    }

    /// <summary>
    /// Gets the industrial cost, the net price and the gross margin (amount and percentage) per line and for the quote. Reserved
    /// to the roles that see costs.
    /// </summary>
    /// <param name="id">The quote.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The figures.</returns>
    [HttpGet("margin", Name = "sales.quotes.margin")]
    [ModuleAccess(QuotesController.Module)]
    [ProducesResponseType<ApiResponse<MarginResult>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Margin(Guid id, CancellationToken cancellationToken)
    {
        var margin = await mediator.Send(new GetQuoteMarginQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.messages.quote_margin_retrieved", "Quote margin retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(margin, message));
    }

    /// <summary>
    /// What-if on the quote, never saved: the global discount that reaches a target margin percentage or a target total price,
    /// or the effect of a discount percentage. Reserved to the roles that see costs.
    /// </summary>
    /// <param name="id">The quote.</param>
    /// <param name="body">The "mode", the "value" and the optional "surcharge_amount", "setup_cost" and "cost_exchange_rate".</param>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The current and the simulated figures.</returns>
    [HttpPost("simulate", Name = "sales.quotes.simulate")]
    [ModuleAccess(QuotesController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<QuoteSimulationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Simulate(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SimulateQuoteMarginQuery> validator, CancellationToken cancellationToken)
    {
        var query = await QuoteCpqPayload.SimulateAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var simulation = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.messages.quote_simulated", "Quote simulated successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(simulation, message));
    }

    /// <summary>
    /// Lists every revision of the quote (Rev 1, 2, ...), oldest first, with the revision notes and which one is current.
    /// </summary>
    /// <param name="id">Any revision of the quote.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The revisions.</returns>
    [HttpGet("revisions", Name = "sales.quotes.revisions")]
    [ModuleAccess(QuotesController.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<QuoteRevisionDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Revisions(Guid id, CancellationToken cancellationToken)
    {
        var revisions = await mediator.Send(new ListQuoteRevisionsQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.messages.quote_revisions_list", "Quote revisions retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(revisions, message));
    }

    /// <summary>
    /// Compares two revisions of the same quote: lines added, removed and modified, with the effect on totals and margin. Cost and
    /// margin deltas are hidden from the roles that do not see costs.
    /// </summary>
    /// <param name="id">The first revision.</param>
    /// <param name="otherId">The second revision.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The differences.</returns>
    [HttpGet("diff/{otherId:guid}", Name = "sales.quotes.diff")]
    [ModuleAccess(QuotesController.Module)]
    [ProducesResponseType<ApiResponse<QuoteDiffDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Diff(Guid id, Guid otherId, CancellationToken cancellationToken)
    {
        var diff = await mediator.Send(new GetQuoteRevisionDiffQuery(id, otherId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.messages.quote_diff_retrieved", "Quote comparison retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(diff, message));
    }

    /// <summary>
    /// Gets the approval levels the quote needs against the thresholds of the company, with the decision of each level; the
    /// figures are left out for the roles that do not see costs.
    /// </summary>
    /// <param name="id">The quote.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The evaluation, whether the quote is cleared and the requests.</returns>
    [HttpGet("approvals", Name = "sales.quotes.approvals.index")]
    [ModuleAccess(QuotesController.Module)]
    [ProducesResponseType<ApiResponse<QuoteApprovalsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Approvals(Guid id, CancellationToken cancellationToken)
    {
        var approvals = await mediator.Send(new ListQuoteApprovalsQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.messages.quote_approvals_list", "Quote approvals retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(approvals, message));
    }

    /// <summary>
    /// Evaluates the discounts and the margin of the quote against the approval tiers: a quote that breaches a threshold becomes
    /// pending approval until every level approves, a quote within standard terms is left as it is (empty list). Send an
    /// "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The quote.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The requests opened.</returns>
    [HttpPost("approvals/submit", Name = "sales.quotes.approvals.submit")]
    [ModuleAccess(QuotesController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<QuoteApprovalRequestDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Submit(Guid id, CancellationToken cancellationToken)
    {
        var opened = await mediator.Send(new SubmitQuoteApprovalCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.messages.quote_approval_submitted", "Quote submitted for approval", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(opened, message));
    }

    /// <summary>
    /// Approves the lowest pending approval level the caller can decide; the last approval approves the quote. Send an
    /// "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The quote.</param>
    /// <param name="body">The optional body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The decided request.</returns>
    [HttpPost("approvals/approve", Name = "sales.quotes.approvals.approve")]
    [ModuleAccess(QuotesController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<QuoteApprovalRequestDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Approve(
        Guid id,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body,
        [FromServices] IValidator<ApproveQuoteApprovalCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await QuoteCpqPayload.ApproveAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var decided = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.messages.quote_approval_approved", "Approval level approved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(decided, message));
    }

    /// <summary>
    /// Rejects the quote at the lowest pending approval level the caller can decide, with the reason; the other pending levels
    /// are closed. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The quote.</param>
    /// <param name="body">The "rejection_reason".</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The decided request.</returns>
    [HttpPost("approvals/reject", Name = "sales.quotes.approvals.reject")]
    [ModuleAccess(QuotesController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<QuoteApprovalRequestDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Reject(
        Guid id,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body,
        [FromServices] IValidator<RejectQuoteApprovalCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await QuoteCpqPayload.RejectAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var decided = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.messages.quote_approval_rejected", "Quote rejected", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(decided, message));
    }

    /// <summary>
    /// Renders the quote PDF in the chosen language ("locale": it, de, fr, en), with the unit breakdown or only the package price
    /// ("show_technical_details", default true), for the live preview of the editor.
    /// </summary>
    /// <param name="id">The quote.</param>
    /// <param name="locale">The language.</param>
    /// <param name="showTechnicalDetails">Whether to list the unit breakdown.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The PDF.</returns>
    [HttpGet("preview-pdf", Name = "sales.quotes.preview-pdf")]
    [ModuleAccess(QuotesController.Module)]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK, "application/pdf")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> PreviewPdf(Guid id, [FromQuery] string? locale, [FromQuery(Name = "show_technical_details")] string? showTechnicalDetails, CancellationToken cancellationToken)
    {
        var query = QuoteCpqPayload.PreviewPdf(id, locale, showTechnicalDetails);
        var file = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        Response.Headers.ContentDisposition = $"inline; filename=\"{file.FileName}\"";
        return File(file.Content.ToArray(), "application/pdf");
    }
}
