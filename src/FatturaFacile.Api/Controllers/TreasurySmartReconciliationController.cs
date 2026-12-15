// <copyright file="TreasurySmartReconciliationController.cs" company="Fattura Facile">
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
using FatturaFacile.Application.Treasury.SmartReconciliation;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The smart reconciliation workbench, module "treasury" (Laravel "SmartReconciliationController"): statement lines with ranked
/// proposals, one click apply and reject, and the undo of a reconciliation.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/treasury/smart-reconciliation")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class TreasurySmartReconciliationController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The module that guards the endpoints.</summary>
    public const string Module = TreasuryMovementsController.Module;

    /// <summary>Lists the statement lines with their proposals.</summary>
    /// <param name="status">"open" (default), "reconciled" or "all".</param>
    /// <param name="direction">"credit" or "debit".</param>
    /// <param name="statementId">The statement.</param>
    /// <param name="search">A text of description, counterpart or reference.</param>
    /// <param name="minConfidence">The minimum confidence of a pending proposal.</param>
    /// <param name="withProposals">Only lines with a pending proposal.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of lines.</returns>
    [HttpGet("lines", Name = "treasury.smart-reconciliation.lines")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SmartLineDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Lines(
        [FromQuery(Name = "status")] string? status,
        [FromQuery(Name = "direction")] string? direction,
        [FromQuery(Name = "statement_id")] Guid? statementId,
        [FromQuery(Name = "search")] string? search,
        [FromQuery(Name = "min_confidence")] int? minConfidence,
        [FromQuery(Name = "with_proposals")] string? withProposals,
        CancellationToken cancellationToken)
    {
        var query = new ListSmartLinesQuery(GridRequestReader.Read(Request.Query))
        {
            Status = status,
            Direction = direction,
            StatementId = statementId,
            Search = search,
            MinConfidence = minConfidence,
            WithProposals = string.Equals(withProposals, "1", StringComparison.Ordinal) || string.Equals(withProposals, "true", StringComparison.OrdinalIgnoreCase),
        };
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("treasury.messages.smart_lines_retrieved", "Reconciliation lines", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Gives the counters of the workbench.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The counters.</returns>
    [HttpGet("summary", Name = "treasury.smart-reconciliation.summary")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<SmartSummaryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Summary(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetSmartSummaryQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.smart_summary", "Reconciliation summary", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Computes the proposals of a statement, optionally booking the confident ones. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The statement and "auto_apply".</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The counters.</returns>
    [HttpPost("run", Name = "treasury.smart-reconciliation.run")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SmartRunDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Run([FromBody] JsonElement body, [FromServices] IValidator<RunSmartReconciliationCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TreasurySmartPayload.RunAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.smart_run", "Reconciliation run", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Recomputes the proposals of a line.</summary>
    /// <param name="id">The line.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The line with its new proposals.</returns>
    [HttpPost("lines/{id:guid}/refresh", Name = "treasury.smart-reconciliation.refresh")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SmartLineDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Refresh(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new RefreshSmartLineCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.smart_refreshed", "Proposals refreshed", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Takes back a reconciliation: payments and postings are reversed. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The line.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The open line.</returns>
    [HttpPost("lines/{id:guid}/unmatch", Name = "treasury.smart-reconciliation.unmatch")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SmartLineDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Unmatch(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new UnmatchSmartLineCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.smart_unmatched", "Reconciliation undone", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Books a proposal. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The proposal.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The reconciled line.</returns>
    [HttpPost("proposals/{id:guid}/apply", Name = "treasury.smart-reconciliation.apply")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SmartLineDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Apply(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ApplySmartProposalCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.smart_applied", "Proposal applied", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Discards a proposal: it is not proposed again for the line.</summary>
    /// <param name="id">The proposal.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rejected proposal.</returns>
    [HttpPost("proposals/{id:guid}/reject", Name = "treasury.smart-reconciliation.reject")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SmartProposalDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Reject(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new RejectSmartProposalCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.smart_rejected", "Proposal rejected", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
