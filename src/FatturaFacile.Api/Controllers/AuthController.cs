// <copyright file="AuthController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Claims;
using System.Text.Json.Serialization;
using Asp.Versioning;
using FatturaFacile.Api.Security;
using FatturaFacile.Api.Siem;
using FatturaFacile.Application.Iam.Sessions;
using FatturaFacile.Application.Platform.Session;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Siem;
using FatturaFacile.Infrastructure.Identity;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Session endpoints that complement the Identity API ("/login", "/refresh", ...) mapped on the same prefix.
/// </summary>
/// <param name="mediator">The mediator.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/auth")]
[Produces("application/json")]
public sealed class AuthController(ISender mediator) : ControllerBase
{
    /// <summary>
    /// Issues the antiforgery cookies of the SPA ("XSRF-TOKEN"); call it before login and after login or logout.
    /// </summary>
    /// <param name="issuer">The token issuer.</param>
    /// <returns>No content.</returns>
    [HttpGet("csrf-cookie")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public IActionResult CsrfCookie([FromServices] XsrfCookieIssuer issuer)
    {
        ArgumentNullException.ThrowIfNull(issuer);
        issuer.Issue(HttpContext);
        return NoContent();
    }

    /// <summary>
    /// Gets the profile of the authenticated user with the active tenant and the memberships.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The profile.</returns>
    [HttpGet("profile")]
    [Authorize]
    [ProducesResponseType<ApiResponse<ProfileDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Profile(CancellationToken cancellationToken)
    {
        var profile = await mediator.Send(new GetProfileQuery(), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(profile));
    }

    /// <summary>
    /// Switches the preferred tenant of the authenticated user; a null tenant clears the preference.
    /// </summary>
    /// <param name="request">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The active tenant.</returns>
    [HttpPost("switch-tenant")]
    [Authorize]
    [ProducesResponseType<ApiResponse<SwitchTenantResult>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<IActionResult> SwitchTenant([FromBody] SwitchTenantRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return SwitchTenantCoreAsync(request, cancellationToken);
    }

    /// <summary>
    /// Ends the session: the server-side session of the request is revoked (the cookie and the bearer token stop
    /// working at once) and the SPA cookies are cleared.
    /// </summary>
    /// <param name="signInManager">The sign-in manager.</param>
    /// <param name="auditor">The access audit log.</param>
    /// <param name="impersonationOnly">Whether only a running impersonation ends, so that the owner stays signed in.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>No content.</returns>
    [HttpPost("logout")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public Task<IActionResult> Logout(
        [FromServices] SignInManager<ApplicationUser> signInManager,
        [FromServices] AuthenticationAuditor auditor,
        [FromQuery(Name = "impersonation_only")] bool impersonationOnly = false,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(auditor);
        ArgumentNullException.ThrowIfNull(signInManager);
        return LogoutCoreAsync(signInManager, auditor, impersonationOnly, cancellationToken);
    }

    private async Task<IActionResult> LogoutCoreAsync(SignInManager<ApplicationUser> signInManager, AuthenticationAuditor auditor, bool impersonationOnly, CancellationToken cancellationToken)
    {
        var impersonating = User.HasClaim(c => string.Equals(c.Type, FatturaFacileClaimTypes.Impersonator, StringComparison.Ordinal));
        ImpersonationCookie.Clear(HttpContext);
        if (impersonationOnly && !impersonating)
        {
            // The impersonation is over already: the session of the caller is not the one to close.
            return NoContent();
        }

        // The member did not sign out: the end of an impersonation is recorded in the security audit instead.
        if (!impersonating && Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), CultureInfo.InvariantCulture, out var userId))
        {
            await auditor.RecordAsync(AccessEventTypes.Logout, (userId, null), "logout", cancellationToken).ConfigureAwait(false);
        }

        _ = await mediator.Send(new RevokeCurrentSessionCommand(), cancellationToken).ConfigureAwait(false);
        if (!impersonationOnly)
        {
            await signInManager.SignOutAsync().ConfigureAwait(false);
        }

        XsrfCookieIssuer.Clear(HttpContext);
        return NoContent();
    }

    private async Task<IActionResult> SwitchTenantCoreAsync(SwitchTenantRequest request, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new SwitchTenantCommand(request.TenantId), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result));
    }

    /// <summary>
    /// Body of the tenant switch.
    /// </summary>
    /// <param name="TenantId">The tenant to activate, or <see langword="null"/>.</param>
    public sealed record SwitchTenantRequest([property: JsonPropertyName("tenant_id")] Guid? TenantId);
}
