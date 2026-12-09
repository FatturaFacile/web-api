// <copyright file="AgentCommissionsZonesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.AgentCommissions;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.AgentCommissions.Common;
using FatturaFacile.Application.AgentCommissions.Zones;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The commission zones: a country, optionally narrowed to provinces or cantons.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/agent-commissions/zones")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AgentCommissionsZonesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the commission zones.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The zones by code.</returns>
    [HttpGet("", Name = "agent-commissions.zones.index")]
    [ModuleAccess(AgentCommissionsModule.Name)]
    [ModuleAccess(AgentCommissionsModule.View)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ZoneDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var zones = await mediator.Send(new ListZonesQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("agent_commissions.messages.loaded", "Agent commission data loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(zones, message));
    }

    /// <summary>Creates a commission zone.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The zone.</returns>
    [HttpPost("", Name = "agent-commissions.zones.store")]
    [ModuleAccess(AgentCommissionsModule.Name, ModuleAccessLevel.Write)]
    [ModuleAccess(AgentCommissionsModule.Manage, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ZoneDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateZoneCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AgentCommissionsPayload.CreateZoneAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var zone = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("agent_commissions.messages.saved", "Data saved.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(zone, message));
    }

    /// <summary>Changes a commission zone.</summary>
    /// <param name="id">The zone.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated zone.</returns>
    [HttpPut("{id:guid}", Name = "agent-commissions.zones.update")]
    [ModuleAccess(AgentCommissionsModule.Name, ModuleAccessLevel.Write)]
    [ModuleAccess(AgentCommissionsModule.Manage, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ZoneDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateZoneCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AgentCommissionsPayload.UpdateZoneAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var zone = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("agent_commissions.messages.saved", "Data saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(zone, message));
    }

    /// <summary>Deletes a commission zone; the rules that used it lose the zone and are deactivated.</summary>
    /// <param name="id">The zone.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An empty answer.</returns>
    [HttpDelete("{id:guid}", Name = "agent-commissions.zones.destroy")]
    [ModuleAccess(AgentCommissionsModule.Name, ModuleAccessLevel.Write)]
    [ModuleAccess(AgentCommissionsModule.Manage, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteZoneCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("agent_commissions.messages.deleted", "Item deleted.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }
}
