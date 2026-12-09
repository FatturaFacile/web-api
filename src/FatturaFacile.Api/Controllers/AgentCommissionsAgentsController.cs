// <copyright file="AgentCommissionsAgentsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.AgentCommissions;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.AgentCommissions.Agents;
using FatturaFacile.Application.AgentCommissions.Common;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The agent registry: the contract conditions of the agents on top of the sales representatives. The
/// "invoicing/sales_representatives" side of the same representatives is served by the invoicing commission routes.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/agent-commissions")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AgentCommissionsAgentsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the agent profiles and their conditions.</summary>
    /// <param name="agentType">Only this contractual type.</param>
    /// <param name="isActive">Only the active or the inactive agents.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The profiles, the oldest first.</returns>
    [HttpGet("agents", Name = "agent-commissions.agents.index")]
    [ModuleAccess(AgentCommissionsModule.Name)]
    [ModuleAccess(AgentCommissionsModule.View)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<AgentDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(
        [FromQuery(Name = "agent_type")] string? agentType,
        [FromQuery(Name = "is_active")] string? isActive,
        CancellationToken cancellationToken)
    {
        var agents = await mediator.Send(new ListAgentsQuery(agentType, isActive), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(agents, await LoadedAsync(cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Lists the sales representatives that have no agent profile yet.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The representatives by name.</returns>
    [HttpGet("representatives/available", Name = "agent-commissions.representatives.available")]
    [ModuleAccess(AgentCommissionsModule.Name)]
    [ModuleAccess(AgentCommissionsModule.View)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<AgentRepresentativeDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Representatives(CancellationToken cancellationToken)
    {
        var representatives = await mediator.Send(new ListAvailableRepresentativesQuery(), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(representatives, await LoadedAsync(cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Creates the agent profile of a sales representative.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The profile.</returns>
    [HttpPost("agents", Name = "agent-commissions.agents.store")]
    [ModuleAccess(AgentCommissionsModule.Name, ModuleAccessLevel.Write)]
    [ModuleAccess(AgentCommissionsModule.Manage, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<AgentDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateAgentCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AgentCommissionsPayload.CreateAgentAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var agent = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(agent, await SavedAsync(cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Shows an agent profile.</summary>
    /// <param name="id">The profile.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The profile with its representative and its parent.</returns>
    [HttpGet("agents/{id:guid}", Name = "agent-commissions.agents.show")]
    [ModuleAccess(AgentCommissionsModule.Name)]
    [ModuleAccess(AgentCommissionsModule.View)]
    [ProducesResponseType<ApiResponse<AgentDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var agent = await mediator.Send(new GetAgentQuery(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(agent, await LoadedAsync(cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Changes the contract conditions of an agent.</summary>
    /// <param name="id">The profile.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated profile.</returns>
    [HttpPut("agents/{id:guid}", Name = "agent-commissions.agents.update")]
    [ModuleAccess(AgentCommissionsModule.Name, ModuleAccessLevel.Write)]
    [ModuleAccess(AgentCommissionsModule.Manage, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<AgentDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateAgentCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AgentCommissionsPayload.UpdateAgentAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var agent = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(agent, await SavedAsync(cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Deletes an agent profile.</summary>
    /// <param name="id">The profile.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An empty answer.</returns>
    [HttpDelete("agents/{id:guid}", Name = "agent-commissions.agents.destroy")]
    [ModuleAccess(AgentCommissionsModule.Name, ModuleAccessLevel.Write)]
    [ModuleAccess(AgentCommissionsModule.Manage, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteAgentCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("agent_commissions.messages.deleted", "Item deleted.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }

    private Task<string> SavedAsync(CancellationToken cancellationToken) =>
        messages.TranslateAsync("agent_commissions.messages.saved", "Data saved.", cancellationToken);

    private Task<string> LoadedAsync(CancellationToken cancellationToken) =>
        messages.TranslateAsync("agent_commissions.messages.loaded", "Agent commission data loaded.", cancellationToken);
}
