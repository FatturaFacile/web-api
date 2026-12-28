// <copyright file="LedgerJournalsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.Ledger;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The journals of the general ledger (Laravel "JournalEntryController", module "ledger"): listing, entry by hand, approval
/// workflow (submit, approve, reject), posting of a draft, reversal and the balance check. Reads need the read level of the module,
/// every change the write level. Send an "Idempotency-Key" header to make retries of the writes safe.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(GeneralLedgerModule.Route + "/journals")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class LedgerJournalsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Lists the journals, latest posting date first ("status", "fiscal_period_id", "fiscal_year_id", "fiduciary_verified", grid
    /// protocol, "per_page" default 25).
    /// </summary>
    /// <param name="status">The status filter.</param>
    /// <param name="fiscalPeriodId">The fiscal period filter.</param>
    /// <param name="fiscalYearId">The fiscal year filter.</param>
    /// <param name="fiduciaryVerified">The fiduciary verification filter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    [RoleRule("ledger.journals.view")]
    [HttpGet(Name = "general-ledger.journals.index")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<JournalDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index(
        [FromQuery(Name = "status")] string? status,
        [FromQuery(Name = "fiscal_period_id")] string? fiscalPeriodId,
        [FromQuery(Name = "fiscal_year_id")] string? fiscalYearId,
        [FromQuery(Name = "fiduciary_verified")] string? fiduciaryVerified,
        CancellationToken cancellationToken)
    {
        var query = new ListJournalsQuery(
            GridRequestReader.Read(Request.Query),
            status,
            QueryGuids.Read(fiscalPeriodId),
            QueryGuids.Read(fiscalYearId),
            QueryFlags.Parse(fiduciaryVerified));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("general_ledger.messages.journals_retrieved", "Journal entries retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Saves a journal: posted at once, kept as a draft, or waiting for approval when the tenant requires a second person.
    /// </summary>
    /// <param name="body">The journal.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The journal that was created.</returns>
    [HttpPost(Name = "general-ledger.journals.store")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<JournalDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateJournalCommand> validator, CancellationToken cancellationToken)
    {
        var command = await JournalPayload.Parse(body).EnsureTypesAsync(validator, cancellationToken).ConfigureAwait(false);
        var journal = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = journal.Status switch
        {
            JournalStatuses.PendingApproval => await messages.TranslateAsync("general_ledger.messages.journal_pending_approval", "Journal entry saved and waiting for approval", cancellationToken).ConfigureAwait(false),
            JournalStatuses.Draft => await messages.TranslateAsync("general_ledger.messages.journal_saved_draft", "Journal entry saved as draft", cancellationToken).ConfigureAwait(false),
            _ => await messages.TranslateAsync("general_ledger.messages.journal_posted", "Journal entry posted successfully", cancellationToken).ConfigureAwait(false),
        };
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(journal, message));
    }

    /// <summary>
    /// Checks whether the lines balance, converted to the accounting currency (lenient: no validation errors).
    /// </summary>
    /// <param name="body">The body with the "lines".</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The "is_balanced" flag.</returns>
    [HttpPost("validate-balance", Name = "general-ledger.journals.validate-balance")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> ValidateBalance([FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, CancellationToken cancellationToken)
    {
        var balanced = await mediator.Send(new ValidateJournalBalanceQuery(BalanceLinesPayload.Read(JsonBody.OrEmpty(body))), cancellationToken).ConfigureAwait(false);
        return Ok(new Dictionary<string, bool>(StringComparer.Ordinal) { ["is_balanced"] = balanced });
    }

    /// <summary>
    /// Shows a journal with its lines.
    /// </summary>
    /// <param name="id">The journal identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The journal.</returns>
    [RoleRule("ledger.journals.view")]
    [HttpGet("{id:guid}", Name = "general-ledger.journals.show")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<JournalDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var journal = await mediator.Send(new GetJournalQuery(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(journal));
    }

    /// <summary>
    /// Sends a draft to approval (four-eyes).
    /// </summary>
    /// <param name="id">The journal identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The journal.</returns>
    [HttpPost("{id:guid}/submit", Name = "general-ledger.journals.submit")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<JournalDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Submit(Guid id, CancellationToken cancellationToken)
    {
        var journal = await mediator.Send(new SubmitJournalCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.journal_submitted", "Journal entry submitted for approval", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(journal, message));
    }

    /// <summary>
    /// Approves a journal waiting for approval and posts it; the approver is another person than the author and the submitter.
    /// </summary>
    /// <param name="id">The journal identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The journal.</returns>
    [HttpPost("{id:guid}/approve", Name = "general-ledger.journals.approve")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<JournalDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Approve(Guid id, CancellationToken cancellationToken)
    {
        var journal = await mediator.Send(new ApproveJournalCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.journal_approved", "Journal entry approved and posted", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(journal, message));
    }

    /// <summary>
    /// Posts a draft to the ledger.
    /// </summary>
    /// <param name="id">The journal identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The journal.</returns>
    [RoleRule("ledger.journals.post")]
    [HttpPost("{id:guid}/post", Name = "general-ledger.journals.post")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<JournalDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Post(Guid id, CancellationToken cancellationToken)
    {
        var journal = await mediator.Send(new PostJournalCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.journal_posted", "Journal entry posted successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(journal, message));
    }

    /// <summary>
    /// Rejects a journal waiting for approval; it stays in the ledger as rejected, never posted.
    /// </summary>
    /// <param name="id">The journal identifier.</param>
    /// <param name="body">The body with the "reason".</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The journal.</returns>
    [HttpPost("{id:guid}/reject", Name = "general-ledger.journals.reject")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<JournalDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Reject(
        Guid id,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body,
        [FromServices] IValidator<RejectJournalCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await JournalReasonPayload.Parse(JsonBody.OrEmpty(body)).ToRejectAsync(id, validator, cancellationToken).ConfigureAwait(false);
        var journal = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.journal_rejected", "Journal entry rejected", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(journal, message));
    }

    /// <summary>
    /// Reverses a posted journal with a storno entry on the "reversal_date" (required), with an optional "reason".
    /// </summary>
    /// <param name="id">The journal identifier.</param>
    /// <param name="body">The optional body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The reversal journal.</returns>
    [RoleRule("ledger.journals.post")]
    [HttpPost("{id:guid}/reverse", Name = "general-ledger.journals.reverse")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<JournalDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Reverse(
        Guid id,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body,
        [FromServices] IValidator<ReverseJournalCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await JournalReasonPayload.Parse(JsonBody.OrEmpty(body)).ToReverseAsync(id, validator, cancellationToken).ConfigureAwait(false);
        var journal = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.journal_reversed", "Journal entry reversed successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(journal, message));
    }
}
