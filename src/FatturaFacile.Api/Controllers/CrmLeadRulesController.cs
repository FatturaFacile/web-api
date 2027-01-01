// <copyright file="CrmLeadRulesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Crm.Common;
using FatturaFacile.Application.Crm.LeadAdmin;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The settings, scoring rules and routing rules of leads.</summary>
/// <param name="mediator">The request sender.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/crm")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class CrmLeadRulesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "crm";
    private const string Scoring = "lead_scoring_rule";
    private const string Routing = "lead_routing_rule";

    /// <summary>Reads the lead settings.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The settings.</returns>
    [HttpGet("lead-settings")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ShowSettings(CancellationToken cancellationToken) =>
        await AnswerAsync(await mediator.Send(new GetCrmLeadSettingsQuery(), cancellationToken).ConfigureAwait(false), "retrieved", "lead_setting", cancellationToken).ConfigureAwait(false);

    /// <summary>Changes the lead settings.</summary>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The settings.</returns>
    [HttpPut("lead-settings")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateSettings([FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(CrmBody.Read<SaveCrmLeadSettingsCommand>(body), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "updated", "lead_setting", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Lists the demographic and behavioral rules.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rules.</returns>
    [HttpGet("scoring-rules")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ListScoringRules(CancellationToken cancellationToken) =>
        await AnswerAsync(await mediator.Send(new ListCrmScoringRulesQuery(), cancellationToken).ConfigureAwait(false), "retrieved", Scoring, cancellationToken).ConfigureAwait(false);

    /// <summary>Reads a scoring rule.</summary>
    /// <param name="id">The rule.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the rule.</returns>
    [HttpGet("scoring-rules/{id:guid}")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ShowScoringRule(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListCrmScoringRulesQuery(id), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result[0], "retrieved", Scoring, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Creates a scoring rule.</summary>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rule.</returns>
    [HttpPost("scoring-rules")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<IActionResult> StoreScoringRule([FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(CrmBody.Read<SaveCrmScoringRuleCommand>(body) with { Id = null }, cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("created", Scoring, cancellationToken).ConfigureAwait(false);
        return Created($"/api/v1/crm/scoring-rules/{result.Id}", ApiResponse.Success(result, message));
    }

    /// <summary>Changes a scoring rule.</summary>
    /// <param name="id">The rule.</param>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the rule.</returns>
    [HttpPut("scoring-rules/{id:guid}")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateScoringRule(Guid id, [FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(CrmBody.Read<SaveCrmScoringRuleCommand>(body) with { Id = id }, cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "updated", Scoring, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Deletes a scoring rule.</summary>
    /// <param name="id">The rule.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>204.</returns>
    [HttpDelete("scoring-rules/{id:guid}")]
    [HttpDelete("lead-scoring-rules/{id:guid}")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DestroyScoringRule(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteCrmScoringRuleCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Scores a stored or hypothetical lead without saving.</summary>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The score.</returns>
    [HttpPost("scoring-rules/preview")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> PreviewScore([FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(CrmBody.Read<PreviewCrmLeadScoreQuery>(body), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "retrieved", Scoring, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Lists the field and activity rules.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rules.</returns>
    [HttpGet("lead-scoring-rules")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ListEngagementRules(CancellationToken cancellationToken) =>
        await AnswerAsync(await mediator.Send(new ListCrmEngagementRulesQuery(), cancellationToken).ConfigureAwait(false), "retrieved", Scoring, cancellationToken).ConfigureAwait(false);

    /// <summary>Creates a field or activity rule.</summary>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rule.</returns>
    [HttpPost("lead-scoring-rules")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<IActionResult> StoreEngagementRule([FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(CrmBody.Read<SaveCrmEngagementRuleCommand>(body) with { Id = null }, cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("created", Scoring, cancellationToken).ConfigureAwait(false);
        return Created($"/api/v1/crm/lead-scoring-rules/{result.Id}", ApiResponse.Success(result, message));
    }

    /// <summary>Changes a field or activity rule.</summary>
    /// <param name="id">The rule.</param>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the rule.</returns>
    [HttpPut("lead-scoring-rules/{id:guid}")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateEngagementRule(Guid id, [FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(CrmBody.Read<SaveCrmEngagementRuleCommand>(body) with { Id = id }, cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "updated", Scoring, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Scores the open leads, or one lead, again.</summary>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number of leads.</returns>
    [HttpPost("lead-scoring-rules/recalculate")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<CrmRecalculatedDto>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Recalculate([FromBody] JsonElement body, CancellationToken cancellationToken) =>
        Ok(await mediator.Send(CrmBody.Read<RecalculateCrmLeadScoresCommand>(body), cancellationToken).ConfigureAwait(false));

    /// <summary>Lists the routing rules.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rules.</returns>
    [HttpGet("routing-rules")]
    [HttpGet("lead-routing-rules")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ListRoutingRules(CancellationToken cancellationToken) =>
        await AnswerAsync(await mediator.Send(new ListCrmRoutingRulesQuery(), cancellationToken).ConfigureAwait(false), "retrieved", Routing, cancellationToken).ConfigureAwait(false);

    /// <summary>Reads a routing rule.</summary>
    /// <param name="id">The rule.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the rule.</returns>
    [HttpGet("routing-rules/{id:guid}")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ShowRoutingRule(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListCrmRoutingRulesQuery(id), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result[0], "retrieved", Routing, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Creates a routing rule.</summary>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rule.</returns>
    [HttpPost("routing-rules")]
    [HttpPost("lead-routing-rules")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<IActionResult> StoreRoutingRule([FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(CrmBody.Read<SaveCrmRoutingRuleCommand>(body) with { Id = null }, cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("created", Routing, cancellationToken).ConfigureAwait(false);
        return Created($"/api/v1/crm/routing-rules/{result.Id}", ApiResponse.Success(result, message));
    }

    /// <summary>Changes a routing rule.</summary>
    /// <param name="id">The rule.</param>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the rule.</returns>
    [HttpPut("routing-rules/{id:guid}")]
    [HttpPut("lead-routing-rules/{id:guid}")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateRoutingRule(Guid id, [FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(CrmBody.Read<SaveCrmRoutingRuleCommand>(body) with { Id = id }, cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "updated", Routing, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Deletes a routing rule.</summary>
    /// <param name="id">The rule.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>204.</returns>
    [HttpDelete("routing-rules/{id:guid}")]
    [HttpDelete("lead-routing-rules/{id:guid}")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DestroyRoutingRule(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteCrmRoutingRuleCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Sets the priority of the routing rules from their order.</summary>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rules.</returns>
    [HttpPost("routing-rules/reorder")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ReorderRoutingRules([FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(CrmBody.Read<ReorderCrmRoutingRulesCommand>(body), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "updated", Routing, cancellationToken).ConfigureAwait(false);
    }

    private async Task<IActionResult> AnswerAsync<T>(T result, string verb, string resource, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(result, await messages.ForResourceAsync(verb, resource, cancellationToken).ConfigureAwait(false)));
}
