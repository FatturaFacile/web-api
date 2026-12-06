// <copyright file="PrivacyRetentionGovernanceController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Privacy.Governance;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Privacy.Governance.Retention;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Retention rules of the tenant and the manual trigger of the purge (Laravel "RetentionRuleController", module "system").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/privacy/retention-rules")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class PrivacyRetentionGovernanceController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = PrivacyBreachesGovernanceController.Module;

    /// <summary>
    /// Lists the rules by module; "meta.recent_runs" holds the ten latest purge runs.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rules.</returns>
    [HttpGet("", Name = "privacy.governance.retention-rules.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<DataRetentionRuleDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var overview = await mediator.Send(new ListRetentionRulesQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("privacy.governance.messages.retention_rules_list", "Retention rules retrieved successfully", cancellationToken).ConfigureAwait(false);
        var meta = new Dictionary<string, object?>(StringComparer.Ordinal) { ["recent_runs"] = overview.RecentRuns };
        return Ok(ApiResponse.Success(overview.Rules, message, meta));
    }

    /// <summary>
    /// Runs the retention purge now. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="dryRun">Whether to only count what would be purged.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The run log.</returns>
    [HttpPost("run-now", Name = "privacy.governance.retention-rules.run-now")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RetentionRunLogDto>>(StatusCodes.Status201Created)]
    public async Task<IActionResult> RunNow([FromQuery(Name = "dry_run")] string? dryRun, CancellationToken cancellationToken)
    {
        var log = await mediator.Send(new RunRetentionPurgeCommand(QueryFlags.Parse(dryRun) ?? false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("privacy.governance.messages.retention_run_completed", "Retention purge run completed successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(log, message));
    }

    /// <summary>
    /// Lists the purge runs, newest first, with the grid protocol.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    [HttpGet("runs", Name = "privacy.governance.retention-rules.runs")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<RetentionRunLogDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Runs(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListRetentionRunsQuery(GridRequestReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        return Ok(GridRequestReader.ToResponse(result));
    }

    /// <summary>
    /// Changes a rule; the period and action of a statutory locked rule are fixed (422).
    /// </summary>
    /// <param name="id">The rule identifier.</param>
    /// <param name="body">The rule fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rule.</returns>
    [HttpPut("{id:guid}", Name = "privacy.governance.retention-rules.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DataRetentionRuleDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateRetentionRuleCommand> validator, CancellationToken cancellationToken)
    {
        var payload = RetentionRulePayload.Parse(body, id);
        var rule = await mediator.Send(await payload.EnsureTypesAsync(validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("privacy.governance.messages.retention_rule_updated", "Retention rule updated successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(rule, message));
    }
}
