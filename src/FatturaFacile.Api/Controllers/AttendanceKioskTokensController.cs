// <copyright file="AttendanceKioskTokensController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Attendance;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The removal of the geofence sites and the secrets of their kiosk and badge terminals. A terminal secret is shown once, when it is issued;
/// only its digest is stored. The personnel office (module "attendance") manages both.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/attendance/geofence-sites")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AttendanceKioskTokensController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string OfficeModule = "attendance";

    /// <summary>Deletes a geofence site; the punches already recorded keep their reference and the terminal token of the site stops working.</summary>
    /// <param name="id">The site.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("{id:guid}", Name = "attendance.geofence-sites.destroy")]
    [ModuleAccess(OfficeModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteGeofenceSiteCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("att.message.site_deleted", "Geofence site deleted", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success((object?)null, message));
    }

    /// <summary>Issues the token of the kiosk and hardware terminals of a site: shown once, the previous token stops working. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The site.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response with the site and the one-time token.</returns>
    [HttpPost("{id:guid}/kiosk-token", Name = "attendance.geofence-sites.kiosk-token.issue")]
    [ModuleAccess(OfficeModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<AttKioskTokenDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Issue(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new IssueKioskTokenCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("att.message.kiosk_token_issued", "Kiosk token issued: it is shown only now", cancellationToken).ConfigureAwait(false);
        Response.Headers.CacheControl = "no-store";
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Revokes the token of the kiosk and hardware terminals of a site.</summary>
    /// <param name="id">The site.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("{id:guid}/kiosk-token", Name = "attendance.geofence-sites.kiosk-token.revoke")]
    [ModuleAccess(OfficeModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<AttSiteDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Revoke(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new RevokeKioskTokenCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("att.message.kiosk_token_revoked", "Kiosk token revoked", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
