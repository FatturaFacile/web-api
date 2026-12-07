// <copyright file="ConsolidationRunsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Application.Ledger.Reports;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The consolidation runs (Laravel "ConsolidationRunController", module "ledger"): the runs of a group (list, create, show, delete, lock,
/// verify), their consolidated statements (trial balance, income statement, balance sheet, reclassified statement), the goodwill schedule
/// and the reconciliation of the intercompany balances of a group. Reads need the read level of the module, every change the write level.
/// Send an "Idempotency-Key" header to make retries of the writes safe.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(GeneralLedgerModule.Route + "/consolidation")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ConsolidationRunsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Lists the runs of a group, optionally of one fiscal period ("fiscal_period_id").
    /// </summary>
    /// <param name="id">The group identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The runs without their adjustments.</returns>
    [HttpGet("groups/{id:guid}/runs", Name = "general-ledger.consolidation.runs.index")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ConsolidationRunDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(Guid id, CancellationToken cancellationToken)
    {
        var rows = await mediator.Send(ConsolidationRunPayload.ReadList(id, Request.Query), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(rows));
    }

    /// <summary>
    /// Consolidates a group for a fiscal period and keeps the result as a new version of the run.
    /// </summary>
    /// <param name="id">The group identifier.</param>
    /// <param name="body">The fiscal period.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The run with its adjustments.</returns>
    [HttpPost("groups/{id:guid}/runs", Name = "general-ledger.consolidation.runs.store")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ConsolidationRunDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<RunConsolidationCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ConsolidationRunPayload.ReadRunAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var run = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.consolidation_run_created", "Consolidation run completed", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(run, message));
    }

    /// <summary>
    /// Reconciles the intercompany balances of a group at the end of a fiscal period ("fiscal_period_id").
    /// </summary>
    /// <param name="id">The group identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The reconciliation.</returns>
    [HttpGet("groups/{id:guid}/intercompany-reconciliation", Name = "general-ledger.consolidation.intercompany-reconciliation")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<IntercompanyReconciliationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Reconciliation(Guid id, CancellationToken cancellationToken)
    {
        var report = await mediator.Send(ConsolidationRunPayload.ReadReconciliation(id, Request.Query), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(report));
    }

    /// <summary>
    /// Reads a run with its adjustments.
    /// </summary>
    /// <param name="runId">The run identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The run.</returns>
    [HttpGet("runs/{runId:guid}", Name = "general-ledger.consolidation.runs.show")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<ConsolidationRunDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid runId, CancellationToken cancellationToken)
    {
        var run = await mediator.Send(new GetConsolidationRunQuery(runId), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(run));
    }

    /// <summary>
    /// Deletes a run that is not locked, with its balances and adjustments.
    /// </summary>
    /// <param name="runId">The run identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An envelope without data.</returns>
    [HttpDelete("runs/{runId:guid}", Name = "general-ledger.consolidation.runs.destroy")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Destroy(Guid runId, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteConsolidationRunCommand(runId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.consolidation_run_deleted", "Consolidation run deleted", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }

    /// <summary>
    /// Reads the consolidated balance sheet of a run.
    /// </summary>
    /// <param name="runId">The run identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The balance sheet.</returns>
    [HttpGet("runs/{runId:guid}/balance-sheet", Name = "general-ledger.consolidation.runs.balance-sheet")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<BalanceSheetReportDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> BalanceSheet(Guid runId, CancellationToken cancellationToken)
    {
        var report = await mediator.Send(new GetConsolidatedBalanceSheetQuery(runId), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(report));
    }

    /// <summary>
    /// Reads the consolidated income statement of a run.
    /// </summary>
    /// <param name="runId">The run identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The income statement.</returns>
    [HttpGet("runs/{runId:guid}/income-statement", Name = "general-ledger.consolidation.runs.income-statement")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<IncomeStatementReportDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> IncomeStatement(Guid runId, CancellationToken cancellationToken)
    {
        var report = await mediator.Send(new GetConsolidatedIncomeStatementQuery(runId), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(report));
    }

    /// <summary>
    /// Reads the consolidated trial balance of a run.
    /// </summary>
    /// <param name="runId">The run identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The trial balance.</returns>
    [HttpGet("runs/{runId:guid}/trial-balance", Name = "general-ledger.consolidation.runs.trial-balance")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<TrialBalanceReportDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> TrialBalance(Guid runId, CancellationToken cancellationToken)
    {
        var report = await mediator.Send(new GetConsolidatedTrialBalanceQuery(runId), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(report));
    }

    /// <summary>
    /// Reads the consolidated figures of a run laid out by a statement scheme ("scheme_id").
    /// </summary>
    /// <param name="runId">The run identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The statement.</returns>
    [HttpGet("runs/{runId:guid}/reclassified", Name = "general-ledger.consolidation.runs.reclassified")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<ConsolidatedReclassifiedDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Reclassified(Guid runId, CancellationToken cancellationToken)
    {
        var report = await mediator.Send(ConsolidationRunPayload.ReadReclassified(runId, Request.Query), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(report));
    }

    /// <summary>
    /// Reads the goodwill schedule of a run.
    /// </summary>
    /// <param name="runId">The run identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The goodwill schedule.</returns>
    [HttpGet("runs/{runId:guid}/goodwill-schedule", Name = "general-ledger.consolidation.runs.goodwill-schedule")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<GoodwillScheduleDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GoodwillSchedule(Guid runId, CancellationToken cancellationToken)
    {
        var schedule = await mediator.Send(new GetConsolidationGoodwillScheduleQuery(runId), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(schedule));
    }

    /// <summary>
    /// Verifies a run against the inputs of its group as they are now.
    /// </summary>
    /// <param name="runId">The run identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result of the verification.</returns>
    [HttpGet("runs/{runId:guid}/verify", Name = "general-ledger.consolidation.runs.verify")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<ConsolidationVerificationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Verify(Guid runId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new VerifyConsolidationRunQuery(runId), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result));
    }

    /// <summary>
    /// Locks a run so that it can no longer be deleted.
    /// </summary>
    /// <param name="runId">The run identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The locked run.</returns>
    [HttpPost("runs/{runId:guid}/lock", Name = "general-ledger.consolidation.runs.lock")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ConsolidationRunDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Lock(Guid runId, CancellationToken cancellationToken)
    {
        var run = await mediator.Send(new LockConsolidationRunCommand(runId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.consolidation_run_locked", "Consolidation run locked", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(run, message));
    }
}
