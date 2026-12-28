// <copyright file="IntercompanyRunsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Intercompany;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Intercompany;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The guided consolidation of a group: scope validation, the run workflow (advance, lock, post, reopen), the elimination journal and
/// the manual adjustments. The user must reach every entity of the group.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/intercompany")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class IntercompanyRunsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "intercompany";
    private const string CsrfCategory = "Security";
    private const string CsrfRule = "SCS0016:Controller method is potentially vulnerable to Cross Site Request Forgery (CSRF)";
    private const string CsrfReason = "Every unsafe request is checked by the CsrfProtectionMiddleware before routing.";

    /// <summary>The scope checks of a group for a fiscal period ("fiscal_period_id"), before a run.</summary>
    /// <param name="groupId">The consolidation group.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("groups/{groupId:guid}/scope-validation", Name = "intercompany.scope-validation")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IntercompanyScopeValidationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> GroupScopeValidation(Guid groupId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(IntercompanyPayload.ScopeValidation(groupId, Request.Query), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("loaded", "Data loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>The scope checks of the group of a run, for the period of the run.</summary>
    /// <param name="runId">The consolidation run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("runs/{runId:guid}/scope-validation", Name = "intercompany.runs.scope-validation")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IntercompanyScopeValidationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ScopeValidation(Guid runId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetIntercompanyRunScopeValidationQuery(runId), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("loaded", "Data loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>The workflow state and history of a run.</summary>
    /// <param name="runId">The consolidation run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("runs/{runId:guid}/workflow", Name = "intercompany.runs.workflow")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IntercompanyRunWorkflowDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Workflow(Guid runId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetIntercompanyRunWorkflowQuery(runId), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("loaded", "Data loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Moves a run to another status. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="runId">The consolidation run.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("runs/{runId:guid}/workflow/advance", Name = "intercompany.runs.advance")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IntercompanyRunWorkflowDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(CsrfCategory, CsrfRule, Justification = CsrfReason)]
    public async Task<IActionResult> Advance(Guid runId, [FromBody] JsonElement body, [FromServices] IValidator<AdvanceIntercompanyRunCommand> validator, CancellationToken cancellationToken)
    {
        var command = await IntercompanyPayload.AdvanceRunAsync(runId, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("runAdvanced", "Consolidation advanced.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Reopens a locked or posted run with a reason.</summary>
    /// <param name="runId">The consolidation run.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("runs/{runId:guid}/reopen", Name = "intercompany.runs.reopen")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IntercompanyRunWorkflowDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(CsrfCategory, CsrfRule, Justification = CsrfReason)]
    public async Task<IActionResult> Reopen(Guid runId, [FromBody] JsonElement body, [FromServices] IValidator<ReopenIntercompanyRunCommand> validator, CancellationToken cancellationToken)
    {
        var command = await IntercompanyPayload.ReopenRunAsync(runId, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("runReopened", "Consolidation reopened.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>The elimination and consolidation journal of a run, filtered by "type" and "entity_tenant_id".</summary>
    /// <param name="runId">The consolidation run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("runs/{runId:guid}/elimination-ledger", Name = "intercompany.runs.elimination-ledger")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IntercompanyEliminationLedgerDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> EliminationLedger(Guid runId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(IntercompanyPayload.EliminationLedger(runId, Request.Query), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("loaded", "Data loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>The manual adjustments of a run, the voided ones included.</summary>
    /// <param name="runId">The consolidation run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("runs/{runId:guid}/manual-adjustments", Name = "intercompany.runs.manual-adjustments.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<IntercompanyManualAdjustmentDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ManualAdjustments(Guid runId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListIntercompanyManualAdjustmentsQuery(runId), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("listed", "List loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Adds a manual adjustment to a run. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="runId">The consolidation run.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("runs/{runId:guid}/manual-adjustments", Name = "intercompany.runs.manual-adjustments.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IntercompanyManualAdjustmentDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(CsrfCategory, CsrfRule, Justification = CsrfReason)]
    public async Task<IActionResult> CreateManualAdjustment(Guid runId, [FromBody] JsonElement body, [FromServices] IValidator<CreateIntercompanyManualAdjustmentCommand> validator, CancellationToken cancellationToken)
    {
        var command = await IntercompanyPayload.ManualAdjustmentAsync(runId, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("adjustmentCreated", "Manual adjustment added.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Voids a manual adjustment.</summary>
    /// <param name="id">The adjustment.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("manual-adjustments/{id:guid}", Name = "intercompany.manual-adjustments.void")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IntercompanyManualAdjustmentDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [SuppressMessage(CsrfCategory, CsrfRule, Justification = CsrfReason)]
    public async Task<IActionResult> VoidManualAdjustment(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new VoidIntercompanyManualAdjustmentCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("adjustmentVoided", "Manual adjustment voided.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private Task<string> MessageAsync(string key, string fallback, CancellationToken cancellationToken) =>
        messages.TranslateAsync("intercompany.message." + key, fallback, cancellationToken);
}
