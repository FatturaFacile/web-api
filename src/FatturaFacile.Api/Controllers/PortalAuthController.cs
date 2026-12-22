// <copyright file="PortalAuthController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Portal;
using FatturaFacile.Application.Portal;
using FatturaFacile.Application.Portal.Auth;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Passwordless magic-link authentication endpoints for the customer portal (Laravel "PortalAuthController").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/portal/auth")]
[Produces("application/json")]
[AllowAnonymous]
public sealed class PortalAuthController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Requests a single-use 15-minute magic sign-in link for a customer email address.
    /// </summary>
    /// <param name="payload">The email payload.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An accepted response.</returns>
    [HttpPost("request-link", Name = "portal.auth.request-link")]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status202Accepted)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> RequestLink([FromBody] RequestPortalLinkPayload payload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payload);
        return RequestLinkCoreAsync(payload, cancellationToken);
    }

    /// <summary>
    /// Exchanges a magic-link token (and optional OTP) for a portal bearer session.
    /// </summary>
    /// <param name="payload">The verification payload.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Either an OTP challenge or an authenticated bearer session.</returns>
    [HttpPost("verify", Name = "portal.auth.verify")]
    [ProducesResponseType<ApiResponse<PortalAuthVerifyResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status410Gone)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public Task<IActionResult> Verify([FromBody] VerifyPortalLinkPayload payload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payload);
        return VerifyCoreAsync(payload, cancellationToken);
    }

    /// <summary>
    /// Revokes the active customer portal bearer session.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An envelope confirming sign-out.</returns>
    [HttpPost("logout", Name = "portal.auth.logout")]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Logout(CancellationToken cancellationToken)
    {
        _ = await mediator.Send(
            new LogoutPortalSessionCommand(
                PortalHttpRequest.BearerToken(Request),
                PortalHttpRequest.IpAddress(HttpContext),
                PortalHttpRequest.UserAgent(Request)),
            cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("portal.messages.logged_out", "Signed out successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }

    private async Task<IActionResult> RequestLinkCoreAsync(RequestPortalLinkPayload payload, CancellationToken cancellationToken)
    {
        var fallbackBaseUrl = $"{Request.Scheme}://{Request.Host}";
        _ = await mediator.Send(
            new RequestPortalLinkCommand(payload.Email, Request.Host.Host, PortalHttpRequest.Slug(Request), fallbackBaseUrl),
            cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync(
            "portal.messages.link_requested",
            "If the email address is registered, you will receive a sign-in link shortly.",
            cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status202Accepted, ApiResponse.Success<object>(data: null, message));
    }

    private async Task<IActionResult> VerifyCoreAsync(VerifyPortalLinkPayload payload, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new VerifyPortalLinkCommand(
                payload.Token,
                payload.Otp,
                payload.AcceptPrivacy ?? false,
                PortalHttpRequest.IpAddress(HttpContext),
                PortalHttpRequest.UserAgent(Request)),
            cancellationToken).ConfigureAwait(false);

        var (key, fallback) = string.Equals(result.Status, "otp_required", StringComparison.Ordinal)
            ? ("portal.messages.otp_required", "A one-time verification code has been sent to your email.")
            : ("portal.messages.authenticated", "Signed in to the portal successfully");
        var message = await messages.TranslateAsync(key, fallback, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
