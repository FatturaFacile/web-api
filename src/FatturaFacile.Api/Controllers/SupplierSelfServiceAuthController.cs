// <copyright file="SupplierSelfServiceAuthController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Portal;
using FatturaFacile.Api.SupplierPortals;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.SupplierPortals;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FatturaFacile.Api.Controllers;

/// <summary>The sign-in of suppliers. Anonymous: the mailed single-use link or code, then the bearer session, are the credentials. Only POST changes anything.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/supplier-self-service")]
[Produces("application/json")]
[AllowAnonymous]
public sealed class SupplierSelfServiceAuthController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Exchanges an access link for a session.</summary>
    /// <param name="input">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpPost("auth/exchange", Name = "supplier-self-service.auth.exchange")]
    [EnableRateLimiting(RateLimitingSettings.SupplierPortalAuthPolicy)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Exchange([FromBody] RedeemLinkInput input, CancellationToken cancellationToken) =>
        SignedIn(await mediator.Send(new RedeemSupplierLinkCommand(input?.Token ?? string.Empty, SupplierPortalHttp.Client(HttpContext)), cancellationToken).ConfigureAwait(false));

    /// <summary>Mails a one-time code.</summary>
    /// <param name="input">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpPost("auth/login-request", Name = "supplier-self-service.auth.login-request")]
    [EnableRateLimiting(RateLimitingSettings.SupplierPortalAuthPolicy)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> LoginRequest([FromBody] LoginRequestInput input, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new RequestSupplierLoginCommand(input?.Email ?? string.Empty, input?.TenantId), cancellationToken).ConfigureAwait(false)));

    /// <summary>Signs in with a code or a link token.</summary>
    /// <param name="input">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpPost("auth/verify", Name = "supplier-self-service.auth.verify")]
    [EnableRateLimiting(RateLimitingSettings.SupplierPortalAuthPolicy)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Verify([FromBody] VerifyLoginInput input, CancellationToken cancellationToken) =>
        SignedIn(await mediator.Send(new VerifySupplierLoginCommand(input?.Email, input?.Code, input?.Token, SupplierPortalHttp.Client(HttpContext)), cancellationToken).ConfigureAwait(false));

    /// <summary>Finishes a sign-in with the second factor.</summary>
    /// <param name="input">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpPost("auth/second-factor", Name = "supplier-self-service.auth.second-factor")]
    [EnableRateLimiting(RateLimitingSettings.SupplierPortalAuthPolicy)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> SecondFactor([FromBody] SupplierSecondFactorInput input, CancellationToken cancellationToken) =>
        SignedIn(await mediator.Send(new VerifySupplierSecondFactorCommand(input?.SecondFactorToken, input?.Code, SupplierPortalHttp.Client(HttpContext)), cancellationToken).ConfigureAwait(false));

    /// <summary>The current session.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpGet("auth/session", Name = "supplier-self-service.auth.session")]
    [EnableRateLimiting(RateLimitingSettings.SupplierPortalPolicy)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Session(CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetSupplierSessionQuery(PortalHttpRequest.BearerToken(Request)), cancellationToken).ConfigureAwait(false)));

    /// <summary>Ends the session.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpPost("auth/logout", Name = "supplier-self-service.auth.logout")]
    [EnableRateLimiting(RateLimitingSettings.SupplierPortalPolicy)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Logout(CancellationToken cancellationToken) =>
        await SavedAsync(await mediator.Send(new LogoutSupplierCommand(PortalHttpRequest.BearerToken(Request), SupplierPortalHttp.Client(HttpContext)), cancellationToken).ConfigureAwait(false), StatusCodes.Status200OK).ConfigureAwait(false);

    /// <summary>Ends the session.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpPost("logout", Name = "supplier-self-service.logout")]
    [EnableRateLimiting(RateLimitingSettings.SupplierPortalPolicy)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> SignOutSession(CancellationToken cancellationToken) =>
        await SavedAsync(await mediator.Send(new LogoutSupplierCommand(PortalHttpRequest.BearerToken(Request), SupplierPortalHttp.Client(HttpContext)), cancellationToken).ConfigureAwait(false), StatusCodes.Status200OK).ConfigureAwait(false);

    private OkObjectResult SignedIn(SupplierPortalSessionDto result) =>
        result.SecondFactor is { } step ? Ok(ApiResponse.Success(step)) : Ok(ApiResponse.Success(result));

    private async Task<IActionResult> SavedAsync<T>(T result, int status)
    {
        var message = await messages.TranslateAsync("supplier_portal.messages.saved", "Saved", HttpContext.RequestAborted).ConfigureAwait(false);
        return StatusCode(status, ApiResponse.Success(result, message));
    }
}
