// <copyright file="PasskeysController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Security;
using FatturaFacile.Application.Iam.Passkeys;
using FatturaFacile.Application.Responses;
using FatturaFacile.Infrastructure.Identity;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Passkeys (WebAuthn): registration and management for the signed-in user and the anonymous passkey sign-in.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/auth/passkeys")]
[Produces("application/json")]
public sealed class PasskeysController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Lists the active passkeys of the signed-in user.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The passkeys.</returns>
    [HttpGet(Name = "api.v1.iam.passkeys.index")]
    [Authorize]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PasskeyDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var rows = await mediator.Send(new ListPasskeysQuery(), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(rows, await Text("iam.passkeys.listed", "Passkeys retrieved successfully.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Starts the registration ceremony of a new passkey.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The ceremony identifier and the WebAuthn creation options.</returns>
    [HttpPost("options", Name = "api.v1.iam.passkeys.options")]
    [Authorize]
    [EnableRateLimiting(RateLimitingSettings.AuthPolicy)]
    [ProducesResponseType<ApiResponse<PasskeyChallenge>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> RegistrationOptions(CancellationToken cancellationToken)
    {
        var challenge = await mediator.Send(new BeginPasskeyRegistrationCommand(), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(challenge, await Text("iam.passkeys.options", "Passkey registration options created.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Completes the registration ceremony.
    /// </summary>
    /// <param name="request">The ceremony answer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The new passkey (201), with recovery codes when they were issued now.</returns>
    [HttpPost(Name = "api.v1.iam.passkeys.store")]
    [Authorize]
    [EnableRateLimiting(RateLimitingSettings.AuthPolicy)]
    [ProducesResponseType<ApiResponse<RegisteredPasskeyDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request, CancellationToken cancellationToken)
    {
        var created = await mediator.Send(new RegisterPasskeyCommand(request.CeremonyId, request.Name, request.Credential.GetValueOrDefault()), cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(created, await Text("iam.passkeys.registered", "Passkey registered.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Renames a passkey.
    /// </summary>
    /// <param name="id">The passkey identifier.</param>
    /// <param name="request">The new name.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The renamed passkey.</returns>
    [HttpPatch("{id:guid}", Name = "api.v1.iam.passkeys.rename")]
    [Authorize]
    [ProducesResponseType<ApiResponse<PasskeyDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Rename(Guid id, [FromBody] RenameRequest request, CancellationToken cancellationToken)
    {
        var renamed = await mediator.Send(new RenamePasskeyCommand(id, request.Name?.Trim()), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(renamed, await Text("iam.passkeys.renamed", "Passkey renamed.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Revokes a passkey.
    /// </summary>
    /// <param name="id">The passkey identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An empty success envelope.</returns>
    [HttpDelete("{id:guid}", Name = "api.v1.iam.passkeys.destroy")]
    [Authorize]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new RevokePasskeyCommand(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, await Text("iam.passkeys.revoked", "Passkey revoked.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Starts an anonymous passkey sign-in ceremony.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The ceremony identifier and the WebAuthn request options.</returns>
    [HttpPost("login/options", Name = "api.v1.passkeys.login.options")]
    [AllowAnonymous]
    [EnableRateLimiting(RateLimitingSettings.AuthPolicy)]
    [ProducesResponseType<ApiResponse<PasskeyChallenge>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> LoginOptions(CancellationToken cancellationToken)
    {
        var challenge = await mediator.Send(new BeginPasskeyLoginCommand(), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(challenge, await Text("iam.passkeys.login_options", "Passkey sign-in options created.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Signs in with a passkey: bearer tokens, or the session cookie when the useCookies query flag is true.
    /// </summary>
    /// <param name="request">The assertion.</param>
    /// <param name="users">The Identity user manager.</param>
    /// <param name="issuer">The sign-in issuer.</param>
    /// <param name="useCookies">The useCookies query flag ("true" for the session cookie).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tokens (bearer) or a 200 envelope (cookie).</returns>
    [HttpPost("login", Name = "api.v1.passkeys.login")]
    [AllowAnonymous]
    [EnableRateLimiting(RateLimitingSettings.AuthPolicy)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Login(
        [FromBody] LoginRequest request,
        [FromServices] UserManager<ApplicationUser> users,
        [FromServices] SignInIssuer issuer,
        [FromQuery] string? useCookies,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(users);
        ArgumentNullException.ThrowIfNull(issuer);
        return LoginCoreAsync(request, users, issuer, bool.TryParse(useCookies, out var cookies) && cookies, cancellationToken);
    }

    private async Task<IActionResult> LoginCoreAsync(LoginRequest request, UserManager<ApplicationUser> users, SignInIssuer issuer, bool useCookies, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new PasskeyLoginCommand(request.CeremonyId, request.Credential.GetValueOrDefault(), request.TenantId), cancellationToken).ConfigureAwait(false);
        var user = await users.FindByIdAsync(result.UserId.ToString("D", CultureInfo.InvariantCulture)).ConfigureAwait(false)
            ?? throw new InvalidOperationException("The authenticated account vanished.");
        if (result.TenantId is { } tenantId && user.ActiveTenantId != tenantId)
        {
            user.ActiveTenantId = tenantId;
            _ = await users.UpdateAsync(user).ConfigureAwait(false);
        }

        return await issuer.IssueAsync(user, useCookies, PasskeyLoginCommandHandler.AuthMethod).ConfigureAwait(false);
    }

    private Task<string> Text(string key, string fallback, CancellationToken cancellationToken) =>
        messages.TranslateAsync(key, fallback, cancellationToken);

    /// <summary>
    /// The body of the registration answer.
    /// </summary>
    /// <param name="CeremonyId">The ceremony identifier.</param>
    /// <param name="Name">The passkey name.</param>
    /// <param name="Credential">The credential produced by the browser.</param>
    public readonly record struct RegisterRequest(Guid? CeremonyId, string? Name, JsonElement? Credential);

    /// <summary>
    /// The body of the rename.
    /// </summary>
    /// <param name="Name">The new name.</param>
    public readonly record struct RenameRequest(string? Name);

    /// <summary>
    /// The body of the passkey sign-in.
    /// </summary>
    /// <param name="CeremonyId">The ceremony identifier.</param>
    /// <param name="Credential">The assertion produced by the browser.</param>
    /// <param name="TenantId">The tenant to open.</param>
    public readonly record struct LoginRequest(Guid? CeremonyId, JsonElement? Credential, Guid? TenantId);
}
