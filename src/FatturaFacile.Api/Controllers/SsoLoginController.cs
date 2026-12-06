// <copyright file="SsoLoginController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using Asp.Versioning;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Security;
using FatturaFacile.Application.Iam.Sso;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Infrastructure.Identity;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// OpenID Connect sign-in of the authentication module: discovery by e-mail domain, start and callback. A successful
/// callback opens the session like the Identity "/login" endpoint does (bearer tokens, or the session cookie with
/// "?useCookies=true").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/auth/sso")]
[Produces("application/json")]
[AllowAnonymous]
[EnableRateLimiting(RateLimitingSettings.AuthPolicy)]
public sealed class SsoLoginController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The provider segment of the callback route.</summary>
    public const string ProviderKey = "oidc";

    /// <summary>
    /// Finds the single sign-on option of an e-mail address or domain.
    /// </summary>
    /// <param name="request">The e-mail address or domain.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The option (null when none).</returns>
    [HttpPost("discover", Name = "auth.sso.discover")]
    [ProducesResponseType<ApiResponse<DiscoverResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Discover([FromBody] DiscoverRequest request, CancellationToken cancellationToken)
    {
        var option = await mediator.Send(new DiscoverSsoQuery(request.Email, request.Domain), cancellationToken).ConfigureAwait(false);
        Response.Headers.CacheControl = "no-store";
        return Ok(ApiResponse.Success(new DiscoverResponse(option), await messages.TranslateAsync("iam.sso.discovered_option", "Single sign-on option retrieved successfully.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Starts the sign-in of a tenant.
    /// </summary>
    /// <param name="request">The tenant.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The authorization URL.</returns>
    [HttpPost("start", Name = "auth.sso.start")]
    [ProducesResponseType<ApiResponse<SsoStartDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Start([FromBody] StartRequest request, CancellationToken cancellationToken)
    {
        var start = await mediator.Send(new StartSsoLoginCommand(request.TenantId), cancellationToken).ConfigureAwait(false);
        Response.Headers.CacheControl = "no-store";
        return Ok(ApiResponse.Success(start, await messages.TranslateAsync("iam.sso.started", "Single sign-on started.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Completes the sign-in with the code and state returned by the provider.
    /// </summary>
    /// <param name="request">The code and state.</param>
    /// <param name="users">The user manager.</param>
    /// <param name="issuer">The sign-in issuer.</param>
    /// <param name="useCookies">The useCookies query flag ("true" for the session cookie).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The session (see <see cref="SignInIssuer"/>).</returns>
    [HttpPost("callback", Name = "auth.sso.callback")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Callback([FromBody] CallbackRequest request, [FromServices] UserManager<ApplicationUser> users, [FromServices] SignInIssuer issuer, [FromQuery] string? useCookies, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(users);
        ArgumentNullException.ThrowIfNull(issuer);
        return CompleteAsync(request.Code, request.State, users, issuer, useCookies, cancellationToken);
    }

    /// <summary>
    /// The browser redirect target of the provider (code and state in the query string).
    /// </summary>
    /// <param name="provider">The provider key ("oidc").</param>
    /// <param name="code">The authorization code.</param>
    /// <param name="state">The state.</param>
    /// <param name="users">The user manager.</param>
    /// <param name="issuer">The sign-in issuer.</param>
    /// <param name="useCookies">The useCookies query flag ("true" for the session cookie).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The session (see <see cref="SignInIssuer"/>).</returns>
    [HttpGet("{provider}/callback", Name = "api.v1.passkeys.sso.callback")]
    [HttpPost("{provider}/callback", Name = "api.v1.passkeys.sso.callback.post")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> ProviderCallback(string provider, [FromQuery] string? code, [FromQuery] string? state, [FromServices] UserManager<ApplicationUser> users, [FromServices] SignInIssuer issuer, [FromQuery] string? useCookies, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(provider);
        ArgumentNullException.ThrowIfNull(users);
        ArgumentNullException.ThrowIfNull(issuer);
        return string.Equals(provider, ProviderKey, StringComparison.OrdinalIgnoreCase)
            ? CompleteAsync(code, state, users, issuer, useCookies, cancellationToken)
            : Task.FromResult<IActionResult>(NotFound());
    }

    private async Task<IActionResult> CompleteAsync(string? code, string? state, UserManager<ApplicationUser> users, SignInIssuer issuer, string? useCookies, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CompleteSsoLoginCommand(code, state), cancellationToken).ConfigureAwait(false);
        var user = await users.FindByIdAsync(result.UserId.ToString("D", CultureInfo.InvariantCulture)).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(ApplicationUser), result.UserId);
        Response.Headers.CacheControl = "no-store";
        return await issuer.IssueAsync(user, bool.TryParse(useCookies, out var cookies) && cookies, "sso_oidc").ConfigureAwait(false);
    }

    /// <summary>
    /// The body of "discover".
    /// </summary>
    /// <param name="Email">The e-mail address.</param>
    /// <param name="Domain">The domain.</param>
    public readonly record struct DiscoverRequest(string? Email, string? Domain);

    /// <summary>
    /// The answer of "discover".
    /// </summary>
    /// <param name="Sso">The option, or null.</param>
    public readonly record struct DiscoverResponse(SsoDiscoveryDto? Sso);

    /// <summary>
    /// The body of "start".
    /// </summary>
    /// <param name="TenantId">The tenant.</param>
    public readonly record struct StartRequest(Guid? TenantId);

    /// <summary>
    /// The body of "callback".
    /// </summary>
    /// <param name="Code">The authorization code.</param>
    /// <param name="State">The state.</param>
    public readonly record struct CallbackRequest(string? Code, string? State);
}
