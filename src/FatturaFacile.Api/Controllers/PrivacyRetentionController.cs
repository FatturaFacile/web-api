// <copyright file="PrivacyRetentionController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Privacy.Compliance.Retention;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The retention policies, their suggestions and their runs (Laravel "PrivacyOperationsController", module "system").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/settings/privacy")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class PrivacyRetentionController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// The module guarding the privacy endpoints (owners and administrators).
    /// </summary>
    public const string Module = "system";

    /// <summary>
    /// Lists the retention policies; the tables that can have one are in the "available_tables" meta.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The policies.</returns>
    [HttpGet("retention-policies", Name = "settings.privacy.retention-policies.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PrivacyRetentionPolicyDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Policies(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListPrivacyRetentionPoliciesQuery(), cancellationToken).ConfigureAwait(false);
        var meta = new Dictionary<string, object?>(StringComparer.Ordinal) { ["available_tables"] = result.AvailableTables };
        return Ok(ApiResponse.Success(result.Policies, await messages.TranslateAsync("privacy.messages.retrieved", "Data retrieved successfully", cancellationToken).ConfigureAwait(false), meta));
    }

    /// <summary>
    /// Creates or updates the retention policy of a table. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="entryKey">The key of the registered table.</param>
    /// <param name="body">The policy fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The policy.</returns>
    [HttpPut("retention-policies/{entryKey}", Name = "settings.privacy.retention-policies.save")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PrivacyRetentionPolicyDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SavePolicy(
        string entryKey,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement body,
        [FromServices] IValidator<SavePrivacyRetentionPolicyCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SavePrivacyRetentionPolicyCommand(
            entryKey,
            reader.ReadInt(body, "retention_days").Value,
            reader.ReadBoolean(body, "is_active").Value,
            reader.ReadString(body, "legal_basis_note").Value);
        var policy = await mediator.Send(await reader.EnsureTypesAsync(command, validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(policy, await messages.TranslateAsync("privacy.messages.policy_saved", "Retention policy saved", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Deletes the retention policy of a table.
    /// </summary>
    /// <param name="entryKey">The key of the registered table.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An empty answer.</returns>
    [HttpDelete("retention-policies/{entryKey}", Name = "settings.privacy.retention-policies.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeletePolicy(string entryKey, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeletePrivacyRetentionPolicyCommand(entryKey), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>
    /// Lists the suggested retention periods, to be confirmed by the company.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The suggestions.</returns>
    [HttpGet("retention-suggestions", Name = "settings.privacy.retention-suggestions.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PrivacyRetentionSuggestionDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Suggestions(CancellationToken cancellationToken)
    {
        var suggestions = await mediator.Send(new ListPrivacyRetentionSuggestionsQuery(), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(suggestions, await messages.TranslateAsync("privacy.messages.retrieved", "Data retrieved successfully", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Creates the retention policy of a table from its suggestion (inactive unless "activate" is true).
    /// </summary>
    /// <param name="entryKey">The key of the registered table.</param>
    /// <param name="body">The confirmation and the overrides.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The policy.</returns>
    [HttpPost("retention-suggestions/{entryKey}/adopt", Name = "settings.privacy.retention-suggestions.adopt")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PrivacyRetentionPolicyDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> AdoptSuggestion(
        string entryKey,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement body,
        [FromServices] IValidator<AdoptPrivacyRetentionSuggestionCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new AdoptPrivacyRetentionSuggestionCommand(
            entryKey,
            reader.ReadBoolean(body, "confirm").Value,
            reader.ReadInt(body, "retention_days").Value,
            reader.ReadBoolean(body, "activate").Value);
        var policy = await mediator.Send(await reader.EnsureTypesAsync(command, validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(policy, await messages.TranslateAsync("privacy.messages.policy_adopted", "Retention policy created from the suggestion", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Lists the latest 200 retention runs, newest first.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The runs.</returns>
    [HttpGet("retention-runs", Name = "settings.privacy.retention-runs.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PrivacyRetentionRunDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Runs(CancellationToken cancellationToken)
    {
        var runs = await mediator.Send(new ListPrivacyRetentionRunsQuery(), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(runs, await messages.TranslateAsync("privacy.messages.retrieved", "Data retrieved successfully", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Runs the active retention policies (a dry run unless "dry_run" is false), or the one of a table.
    /// </summary>
    /// <param name="body">The options.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The runs.</returns>
    [HttpPost("retention-runs", Name = "settings.privacy.retention-runs.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PrivacyRetentionRunDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> RunRetention(
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement body,
        [FromServices] IValidator<RunPrivacyRetentionCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RunPrivacyRetentionCommand(reader.ReadBoolean(body, "dry_run").Value, reader.ReadString(body, "entry_key").Value);
        var runs = await mediator.Send(await reader.EnsureTypesAsync(command, validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(runs, await messages.TranslateAsync("privacy.messages.retention_executed", "Retention policies executed", cancellationToken).ConfigureAwait(false)));
    }
}
