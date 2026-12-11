// <copyright file="CpqQuotesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Quoting;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Quoting.Compare;
using FatturaFacile.Application.Quoting.Conversion;
using FatturaFacile.Application.Quoting.Documents;
using FatturaFacile.Application.Quoting.Issuing;
using FatturaFacile.Application.Quoting.Quotes;
using FatturaFacile.Application.Quoting.Revisions;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The interactive quotes of the quoting module (Laravel "QuoteController"): the versioned proposal with sections, optional
/// lines and a margin guardrail, its freezing and sending, the comparison of revisions and the conversion of an accepted quote
/// into an order or an invoice, and the new revisions. Modules "cpq_quotes" and, for the manager override, "cpq_quotes_admin". The
/// public customer link lives in "PublicProposalsController".
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/cpq/quotes")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class CpqQuotesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The module of the quotes.</summary>
    public const string Module = "cpq_quotes";

    /// <summary>The module of the manager override.</summary>
    public const string AdminModule = "cpq_quotes_admin";

    private const string Resource = "cpq_quote";

    private const int DefaultPerPage = 25;

    /// <summary>Lists the revisions of the quotes, newest first.</summary>
    /// <param name="filter">The query string filters.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of quote revisions.</returns>
    [HttpGet("", Name = "cpq.quotes.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<CpqQuotePageDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public Task<IActionResult> Index([FromQuery] CpqQuoteListFilter filter, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(filter);
        return IndexAsync(filter, cancellationToken);
    }

    /// <summary>Creates a draft quote (revision 1) with its sections and lines. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The draft.</returns>
    [HttpPost("", Name = "cpq.quotes.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CpqQuoteDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<SaveCpqQuoteCommand> validator, CancellationToken cancellationToken)
    {
        var command = await QuotingPayload.SaveAsync(id: null, body, validator, cancellationToken).ConfigureAwait(false);
        var quote = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("created", Resource, cancellationToken).ConfigureAwait(false);
        return CreatedAtRoute("cpq.quotes.show", new { id = quote.Id, version = "1" }, ApiResponse.Success(quote, message));
    }

    /// <summary>Gets a revision with its sections, lines, audit events, signature envelopes and comments.</summary>
    /// <param name="id">The revision.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The quote with its relations.</returns>
    [HttpGet("{id:guid}", Name = "cpq.quotes.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<CpqQuoteDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var quote = await mediator.Send(new GetCpqQuoteQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("retrieved", Resource, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(quote, message));
    }

    /// <summary>Updates a draft revision; a frozen one answers 422.</summary>
    /// <param name="id">The draft.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated draft.</returns>
    [HttpPut("{id:guid}", Name = "cpq.quotes.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CpqQuoteDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SaveCpqQuoteCommand> validator, CancellationToken cancellationToken)
    {
        var command = await QuotingPayload.SaveAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var quote = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("updated", Resource, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(quote, message));
    }

    /// <summary>Reorders the sections and the lines of a draft, also across sections.</summary>
    /// <param name="id">The draft.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The reordered draft.</returns>
    [HttpPost("{id:guid}/reorder", Name = "cpq.quotes.reorder")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CpqQuoteDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Reorder(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<ReorderCpqQuoteCommand> validator, CancellationToken cancellationToken)
    {
        var command = await QuotingPayload.ReorderAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var quote = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("updated", Resource, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(quote, message));
    }

    /// <summary>
    /// Freezes and sends a revision; the portal token and the optional PIN are shown only once. A margin below the guardrail of
    /// the quote parks the revision in "pending_approval".
    /// </summary>
    /// <param name="id">The revision.</param>
    /// <param name="body">The body, which may be empty.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The sent revision with its link, or the revision pending approval.</returns>
    [HttpPost("{id:guid}/issue", Name = "cpq.quotes.issue")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CpqIssueResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Issue(
        Guid id,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body,
        [FromServices] IValidator<IssueCpqQuoteCommand> validator,
        CancellationToken cancellationToken) =>
        IssueAsync(id, overrideMarginGuardrail: false, body, validator, cancellationToken);

    /// <summary>Manager override of the margin guardrail of the quote: approves and sends the revision.</summary>
    /// <param name="id">The revision.</param>
    /// <param name="body">The body, which may be empty.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The sent revision with its link.</returns>
    [HttpPost("{id:guid}/approve-and-issue", Name = "cpq.quotes.approve-and-issue")]
    [ModuleAccess(AdminModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CpqIssueResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> ApproveAndIssue(
        Guid id,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body,
        [FromServices] IValidator<IssueCpqQuoteCommand> validator,
        CancellationToken cancellationToken) =>
        IssueAsync(id, overrideMarginGuardrail: true, body, validator, cancellationToken);

    /// <summary>
    /// Clones the latest revision of a quote into a new draft with the next revision number; only a revision that is open for the
    /// customer, rejected or expired can be revised.
    /// </summary>
    /// <param name="id">The revision to start from.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The new draft with its sections and lines.</returns>
    [HttpPost("{id:guid}/revisions", Name = "cpq.quotes.revisions")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CpqQuoteDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> CreateRevision(Guid id, CancellationToken cancellationToken)
    {
        var draft = await mediator.Send(new CreateCpqQuoteRevisionCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("quoting.messages.revision_created", "Revision created", cancellationToken).ConfigureAwait(false);
        return CreatedAtRoute("cpq.quotes.show", new { id = draft.Id, version = "1" }, ApiResponse.Success(draft, message));
    }

    /// <summary>Compares two revisions of the same quote.</summary>
    /// <param name="id">The first revision.</param>
    /// <param name="otherId">The second revision.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The added, removed and modified sections and lines, and the variance of the totals.</returns>
    [HttpGet("{id:guid}/compare/{otherId:guid}", Name = "cpq.quotes.compare")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<CpqComparisonDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Compare(Guid id, Guid otherId, CancellationToken cancellationToken)
    {
        var comparison = await mediator.Send(new CompareCpqQuotesQuery(id, otherId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("quoting.messages.compared", "Revisions compared", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(comparison, message));
    }

    /// <summary>Converts an accepted quote into a sales order; repeated, it returns the same order.</summary>
    /// <param name="id">The accepted revision.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The sales order.</returns>
    [HttpPost("{id:guid}/convert-to-order", Name = "cpq.quotes.convert")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CpqOrderConversionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ConvertToOrder(Guid id, CancellationToken cancellationToken)
    {
        var order = await mediator.Send(new ConvertCpqQuoteToSalesOrderCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("quoting.messages.converted_to_order", "Quote converted into a sales order", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(order, message));
    }

    /// <summary>Converts an accepted quote into a sales invoice, whole or as a down payment; repeated, it returns the same invoice.</summary>
    /// <param name="id">The accepted revision.</param>
    /// <param name="body">The body, which may be empty.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The invoice.</returns>
    [HttpPost("{id:guid}/convert-to-invoice", Name = "cpq.quotes.convert-invoice")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CpqInvoiceConversionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ConvertToInvoice(
        Guid id,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body,
        [FromServices] IValidator<ConvertCpqQuoteToInvoiceCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await QuotingPayload.ConvertToInvoiceAsync(id, JsonBody.OrEmpty(body), validator, cancellationToken).ConfigureAwait(false);
        var invoice = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("quoting.messages.converted_to_invoice", "Quote converted into an invoice", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(invoice, message));
    }

    /// <summary>Downloads the signed proposal ("proposal") or the audit certificate ("certificate") as a PDF.</summary>
    /// <param name="id">The revision.</param>
    /// <param name="kind">The document kind.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The PDF.</returns>
    [HttpGet("{id:guid}/documents/{kind}", Name = "cpq.quotes.document")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Document(Guid id, string kind, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new GetCpqQuoteDocumentQuery(id, kind), cancellationToken).ConfigureAwait(false);
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }

    private async Task<IActionResult> IndexAsync(CpqQuoteListFilter filter, CancellationToken cancellationToken)
    {
        var size = DefaultPerPage;
        if (filter.PerPage is not null && !int.TryParse(filter.PerPage, NumberStyles.Integer, CultureInfo.InvariantCulture, out size))
        {
            size = 0;
        }

        var request = new ListCpqQuotesQuery(filter.Status, filter.ContactId, filter.SalesRepId, filter.ExpiringBefore, size, filter.RootQuoteId, filter.Page ?? 1);
        var result = await mediator.Send(request, cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("list_retrieved", Resource, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private async Task<IActionResult> IssueAsync(Guid id, bool overrideMarginGuardrail, JsonElement? body, IValidator<IssueCpqQuoteCommand> validator, CancellationToken cancellationToken)
    {
        var command = await QuotingPayload.IssueAsync(id, overrideMarginGuardrail, JsonBody.OrEmpty(body), validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("quoting.messages.issued", "Quote processed", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
