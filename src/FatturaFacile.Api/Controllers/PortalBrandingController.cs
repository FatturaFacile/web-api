// <copyright file="PortalBrandingController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Portal;
using FatturaFacile.Application.Portal;
using FatturaFacile.Application.Portal.Branding;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Public white-label branding endpoint for the customer portal (Laravel "PortalBrandingController").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/portal/branding")]
[Produces("application/json")]
[AllowAnonymous]
public sealed class PortalBrandingController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Gets the white-label theme of the portal resolved from the custom domain or slug.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The portal branding.</returns>
    [HttpGet("", Name = "portal.branding")]
    [ProducesResponseType<ApiResponse<PortalBrandingDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(CancellationToken cancellationToken)
    {
        var branding = await mediator.Send(
            new GetPortalBrandingQuery(Request.Host.Host, PortalHttpRequest.Slug(Request)),
            cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("portal.messages.branding_retrieved", "Portal branding retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(branding, message));
    }
}
