// <copyright file="GovernanceDashboardController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Governance;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Governance;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The governance dashboard.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The response messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(GovernanceRoutes.Root)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class GovernanceDashboardController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Shows the figures of governance.</summary>
    /// <param name="basis">"residual" (default) or "inherent".</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("dashboard", Name = "governance.dashboard")]
    [ModuleAccess(GovernanceRoutes.Module)]
    [ProducesResponseType<ApiResponse<GovDashboardDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Show([FromQuery] string? basis, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetGovDashboardQuery(basis), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "governance.messages.dashboard_loaded", "Dashboard loaded.", cancellationToken).ConfigureAwait(false);
    }

    private async Task<IActionResult> AnswerAsync<T>(T data, string key, string fallback, CancellationToken cancellationToken)
    {
        var message = await messages.TranslateAsync(key, fallback, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(data, message));
    }
}
