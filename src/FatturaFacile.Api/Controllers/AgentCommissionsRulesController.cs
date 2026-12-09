// <copyright file="AgentCommissionsRulesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.AgentCommissions;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.AgentCommissions.Common;
using FatturaFacile.Application.AgentCommissions.Rules;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The commission rules by product category, customer and zone, with priority and optional progressive tiers.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/agent-commissions/rules")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AgentCommissionsRulesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the commission rules.</summary>
    /// <param name="agentProfileId">Only the rules of this agent profile.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rules by priority and name.</returns>
    [HttpGet("", Name = "agent-commissions.rules.index")]
    [ModuleAccess(AgentCommissionsModule.Name)]
    [ModuleAccess(AgentCommissionsModule.View)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<RuleDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index([FromQuery(Name = "agent_profile_id")] string? agentProfileId, CancellationToken cancellationToken)
    {
        var rules = await mediator.Send(new ListRulesQuery(agentProfileId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("agent_commissions.messages.loaded", "Agent commission data loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(rules, message));
    }

    /// <summary>Simulates which rule wins for an agent, a customer and a product category, or the fallback rate.</summary>
    /// <param name="agentProfileId">The agent profile.</param>
    /// <param name="customerId">The customer.</param>
    /// <param name="productCategoryId">The product category.</param>
    /// <param name="date">The day, "yyyy-MM-dd"; today when omitted.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The winning rule or the fallback rate, and the zones of the customer.</returns>
    [HttpGet("resolve", Name = "agent-commissions.rules.resolve")]
    [ModuleAccess(AgentCommissionsModule.Name)]
    [ModuleAccess(AgentCommissionsModule.View)]
    [ProducesResponseType<ApiResponse<ResolvedRuleDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Resolve(
        [FromQuery(Name = "agent_profile_id")] string? agentProfileId,
        [FromQuery(Name = "customer_id")] string? customerId,
        [FromQuery(Name = "product_category_id")] string? productCategoryId,
        [FromQuery] string? date,
        CancellationToken cancellationToken)
    {
        var resolved = await mediator.Send(new ResolveRuleQuery(agentProfileId, customerId, productCategoryId, date), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("agent_commissions.messages.loaded", "Agent commission data loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(resolved, message));
    }

    /// <summary>Creates a commission rule.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rule.</returns>
    [HttpPost("", Name = "agent-commissions.rules.store")]
    [ModuleAccess(AgentCommissionsModule.Name, ModuleAccessLevel.Write)]
    [ModuleAccess(AgentCommissionsModule.Manage, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RuleDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateRuleCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AgentCommissionsPayload.CreateRuleAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var rule = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("agent_commissions.messages.saved", "Data saved.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(rule, message));
    }

    /// <summary>Changes a commission rule; sending the tiers replaces them.</summary>
    /// <param name="id">The rule.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated rule.</returns>
    [HttpPut("{id:guid}", Name = "agent-commissions.rules.update")]
    [ModuleAccess(AgentCommissionsModule.Name, ModuleAccessLevel.Write)]
    [ModuleAccess(AgentCommissionsModule.Manage, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RuleDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateRuleCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AgentCommissionsPayload.UpdateRuleAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var rule = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("agent_commissions.messages.saved", "Data saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(rule, message));
    }

    /// <summary>Deletes a commission rule with its tiers.</summary>
    /// <param name="id">The rule.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An empty answer.</returns>
    [HttpDelete("{id:guid}", Name = "agent-commissions.rules.destroy")]
    [ModuleAccess(AgentCommissionsModule.Name, ModuleAccessLevel.Write)]
    [ModuleAccess(AgentCommissionsModule.Manage, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteRuleCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("agent_commissions.messages.deleted", "Item deleted.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }
}
