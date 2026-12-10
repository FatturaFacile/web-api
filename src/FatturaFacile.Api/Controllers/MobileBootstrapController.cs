// <copyright file="MobileBootstrapController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Mobile.Bootstrap;
using FatturaFacile.Application.Mobile.Common;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The payload the mobile app loads at start.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/mobile/bootstrap")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class MobileBootstrapController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Gets the user, the company, the workspaces and modules the roles open, the badges, the attendance and the offline sync plan.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The bootstrap payload.</returns>
    [HttpGet(Name = "mobile.bootstrap")]
    [ModuleAccess(MobileModule.Name)]
    [ProducesResponseType<ApiResponse<IReadOnlyDictionary<string, object>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Show(CancellationToken cancellationToken)
    {
        var payload = await mediator.Send(new GetBootstrapQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("mobile.messages.bootstrap", "Bootstrap payload", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(payload, message));
    }
}
