// <copyright file="MobileAuthController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Api.Mobile;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Mobile.Auth;
using FatturaFacile.Application.Responses;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The authorization code and PKCE (S256) flow of the native mobile app. The credentials go through the second factor handshake
/// and the lockout of the login, and the bearer token is issued only to the client that proves the PKCE verifier. Users with two
/// factors get the usual challenge: they finish it on "/auth/two-factor-challenge" and then register the device with
/// "POST /mobile/devices".
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/mobile/auth/pkce")]
[Produces("application/json")]
[AllowAnonymous]
[EnableRateLimiting(RateLimitingSettings.AuthPolicy)]
public sealed class MobileAuthController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The header that carries the trusted device token, which skips the second factor.</summary>
    public const string TrustedDeviceHeader = "X-Trusted-Device-Token";

    /// <summary>
    /// Step 1: checks the credentials and returns a single-use authorization code ("code", "expires_in"); for an account with a second
    /// factor it returns the challenge ("two_factor_required", "challenge_token", "methods") instead.
    /// </summary>
    /// <param name="body">The credentials ("email", "password") and the PKCE fields ("code_challenge", "code_challenge_method").</param>
    /// <param name="trustedDeviceToken">The trusted device token of the "X-Trusted-Device-Token" header, which skips the second factor.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The authorization code or the second factor challenge.</returns>
    [HttpPost("authorize", Name = "mobile.auth.pkce.authorize")]
    [ProducesResponseType<ApiResponse<PkceAuthorizeResult>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> Authorize(
        [FromBody] JsonElement body,
        [FromHeader(Name = TrustedDeviceHeader)] string? trustedDeviceToken,
        [FromServices] IValidator<AuthorizePkceCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await MobilePayload.AuthorizeAsync(body, trustedDeviceToken, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        if (result.Challenge is { } challenge)
        {
            var challengeMessage = await messages.TranslateAsync("mobile.messages.two_factor_required", "Two-factor authentication required.", cancellationToken).ConfigureAwait(false);
            var data = new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["two_factor_required"] = true,
                ["challenge_token"] = challenge.ChallengeToken,
                ["methods"] = challenge.Methods,
                ["expires_in"] = challenge.ExpiresIn,
                ["token_mode"] = challenge.TokenMode,
            };
            return Ok(ApiResponse.Success(data, challengeMessage));
        }

        var message = await messages.TranslateAsync("mobile.messages.code_issued", "Authorization code issued", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(new Dictionary<string, object?>(StringComparer.Ordinal) { ["code"] = result.Code, ["expires_in"] = result.ExpiresIn }, message));
    }

    /// <summary>
    /// Step 2: redeems the one-time authorization code with the PKCE verifier, registers the device and returns the bearer tokens.
    /// </summary>
    /// <param name="body">The code, the verifier and the fields of the device.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tokens, the company and the device session.</returns>
    [HttpPost("token", Name = "mobile.auth.pkce.token")]
    [ProducesResponseType<ApiResponse<PkceTokenDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> Token([FromBody] JsonElement body, [FromServices] IValidator<ExchangePkceCodeCommand> validator, CancellationToken cancellationToken)
    {
        var command = await MobilePayload.ExchangeAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var token = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("mobile.messages.authenticated", "Authenticated successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(token, message));
    }
}
