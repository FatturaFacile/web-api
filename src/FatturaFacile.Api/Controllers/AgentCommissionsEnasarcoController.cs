// <copyright file="AgentCommissionsEnasarcoController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.AgentCommissions.Common;
using FatturaFacile.Application.AgentCommissions.Enasarco;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The Enasarco and FIRR position per agent and calendar year: contribution base against the ceiling (massimale), contributions
/// against the floor (minimale), FIRR accrued.
/// </summary>
/// <param name="mediator">The mediator.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/agent-commissions/enasarco")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AgentCommissionsEnasarcoController(ISender mediator) : ControllerBase
{
    /// <summary>The message of the overview.</summary>
    public const string OverviewMessage = "OK";

    /// <summary>Gets the yearly Enasarco and FIRR position of the agents under the Italian regime; the year is in "meta.year".</summary>
    /// <param name="year">The year, 2000 to 2100; the current year when omitted.</param>
    /// <param name="agentProfileId">Only this agent profile.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The position of every agent.</returns>
    [HttpGet("overview", Name = "agent-commissions.enasarco.overview")]
    [ModuleAccess(AgentCommissionsModule.Name)]
    [ModuleAccess(AgentCommissionsModule.View)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<EnasarcoOverviewRowDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Overview(
        [FromQuery] string? year,
        [FromQuery(Name = "agent_profile_id")] string? agentProfileId,
        CancellationToken cancellationToken)
    {
        var overview = await mediator.Send(new GetEnasarcoOverviewQuery(year, agentProfileId), cancellationToken).ConfigureAwait(false);
        var meta = new Dictionary<string, object?>(StringComparer.Ordinal) { ["year"] = overview.Year };
        return Ok(ApiResponse.Success(overview.Rows, OverviewMessage, meta));
    }
}
