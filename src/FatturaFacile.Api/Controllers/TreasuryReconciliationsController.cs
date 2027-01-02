// <copyright file="TreasuryReconciliationsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.Treasury;
using FatturaFacile.Application.Banking.Statements;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Treasury.Reconciliations;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The bank reconciliations of the treasury, module "treasury" (Laravel "BankReconciliationController"): a statement sent as JSON lines, the
/// automatic reconciliation of its lines with the payments of the batches, the manual match of a line and the approval of the reconciliation.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/treasury")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class TreasuryReconciliationsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The module that guards the endpoints.</summary>
    public const string Module = TreasuryMovementsController.Module;

    /// <summary>
    /// Reconciles the open lines of every imported statement against the open invoices and the reconciliation rules.
    /// Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the number of lines looked at and reconciled.</returns>
    [HttpPost("reconciliation/auto-match", Name = "treasury.reconciliation.auto-match")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<BankAutoMatchDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> AutoMatch(CancellationToken cancellationToken)
    {
        var outcome = await mediator.Send(new AutoMatchBankLinesCommand(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.auto_match_completed", "Reconciliation complete", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(outcome, message));
    }

    /// <summary>Lists the bank reconciliations, the latest period first.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of reconciliations, or the distinct values of a column.</returns>
    [HttpGet("reconciliations", Name = "treasury.reconciliations.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<BankReconciliationDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListReconciliationsQuery(GridRequestReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("treasury.messages.reconciliations_retrieved", "Reconciliations", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Imports a bank statement with its movements into the active tenant: a negative amount is a debit, a positive one a credit. The same
    /// statement cannot be imported twice. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The statement.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the statement.</returns>
    [HttpPost("statements/import", Name = "treasury.statements.import-lines")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TreasuryStatementDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ImportStatement([FromBody] JsonElement body, [FromServices] IValidator<ImportStatementLinesCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TreasuryCollectionsPayload.ImportStatementLinesAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var statement = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.statement_imported", "Bank statement imported successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(statement, message));
    }

    /// <summary>
    /// Runs the automatic reconciliation of a bank statement: each open line that names the reference of a payment of a batch is matched
    /// with it. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The statement to reconcile.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The reconciliation.</returns>
    [HttpPost("reconciliations/auto-reconcile", Name = "treasury.reconciliations.auto-reconcile")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<BankReconciliationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> AutoReconcile([FromBody] JsonElement body, [FromServices] IValidator<AutoReconcileStatementCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TreasuryCollectionsPayload.AutoReconcileAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var reconciliation = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.reconciliation_executed", "Reconciliation executed", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(reconciliation, message));
    }

    /// <summary>
    /// Matches a bank statement line with a record of the books, with an optional allocated amount. Send an "Idempotency-Key" header to make
    /// retries safe.
    /// </summary>
    /// <param name="lineId">The statement line.</param>
    /// <param name="body">The match.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The line, reconciled.</returns>
    [HttpPost("reconciliations/lines/{lineId:guid}/match", Name = "treasury.reconciliations.lines.match")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<BankStatementLineDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> MatchLine(Guid lineId, [FromBody] JsonElement body, [FromServices] IValidator<MatchReconciliationLineCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TreasuryCollectionsPayload.MatchLineAsync(lineId, body, validator, cancellationToken).ConfigureAwait(false);
        var line = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.reconciliation_line_matched", "Statement line matched successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(line, message));
    }

    /// <summary>Approves a bank reconciliation on behalf of the authenticated user. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The reconciliation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The reconciliation, approved.</returns>
    [HttpPost("reconciliations/{id:guid}/approve", Name = "treasury.reconciliations.approve")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<BankReconciliationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Approve(Guid id, CancellationToken cancellationToken)
    {
        var reconciliation = await mediator.Send(new ApproveReconciliationCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.reconciliation_approved", "Reconciliation approved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(reconciliation, message));
    }
}
