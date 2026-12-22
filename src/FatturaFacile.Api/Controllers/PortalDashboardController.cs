// <copyright file="PortalDashboardController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Portal;
using FatturaFacile.Application.Portal;
using FatturaFacile.Application.Portal.Dashboard;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Signed-in customer portal dashboard endpoint (Laravel "PortalDashboardController").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/portal")]
[Produces("application/json")]
[AllowAnonymous]
public sealed class PortalDashboardController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Gets the profile and dashboard of the signed-in customer.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The portal dashboard.</returns>
    [HttpGet("me", Name = "portal.me")]
    [ProducesResponseType<ApiResponse<PortalDashboardDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Me(CancellationToken cancellationToken)
    {
        var dashboard = await mediator.Send(
            new GetPortalDashboardQuery(PortalHttpRequest.BearerToken(Request)),
            cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("portal.messages.dashboard_retrieved", "Portal dashboard retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(dashboard, message));
    }
}
