// <copyright file="AgentCommissionsLookupsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.AgentCommissions.Common;
using FatturaFacile.Application.AgentCommissions.Lookups;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The enumerations of the module as value lists. The labels are not served here: the frontend resolves them from the translation
/// dictionary seeded by the API.
/// </summary>
/// <param name="mediator">The mediator.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/agent-commissions/lookups")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AgentCommissionsLookupsController(ISender mediator) : ControllerBase
{
    /// <summary>Lists the agent types, fiscal regimes, mandates, accrual bases, rate types, split modes, settlement channels, period types and statuses.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The value lists.</returns>
    [HttpGet("", Name = "agent-commissions.lookups")]
    [ModuleAccess(AgentCommissionsModule.Name)]
    [ModuleAccess(AgentCommissionsModule.View)]
    [ProducesResponseType<ApiResponse<LookupsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var lookups = await mediator.Send(new GetLookupsQuery(), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(lookups));
    }
}
