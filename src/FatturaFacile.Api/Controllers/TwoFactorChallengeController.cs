// <copyright file="TwoFactorChallengeController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Security;
using FatturaFacile.Api.Siem;
using FatturaFacile.Application.Iam.Challenge;
using FatturaFacile.Application.Iam.Factors;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Siem;
using FatturaFacile.Infrastructure.Identity;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The second step of a sign-in: answers the challenge opened by "/login" (challenge_token handshake) and sends the
/// e-mail and SMS codes of a pending challenge. A trusted device token requested with remember_device is returned in
/// the <see cref="TrustedDeviceHeader"/> response header (the body is written by the sign-in handler).
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
/// <param name="users">The Identity user manager.</param>
/// <param name="signIn">The sign-in issuer.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/auth")]
[Produces("application/json")]
[AllowAnonymous]
public sealed class TwoFactorChallengeController(ISender mediator, ResourceMessages messages, UserManager<ApplicationUser> users, SignInIssuer signIn) : ControllerBase
{
    /// <summary>
    /// The request and response header that carries the trusted device token.
    /// </summary>
    public const string TrustedDeviceHeader = "X-Trusted-Device-Token";

    /// <summary>
    /// Answers a second factor challenge and signs the user in.
    /// </summary>
    /// <param name="request">The answer.</param>
    /// <param name="useCookies">The useCookies query flag ("true" for the session cookie).</param>
    /// <param name="auditor">The access audit log.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The sign-in response (tokens or session cookie).</returns>
    [HttpPost("two-factor-challenge", Name = "auth.two-factor-challenge")]
    [HttpPost("2fa/challenge", Name = "api.v1.passkeys.2fa.challenge")]
    [EnableRateLimiting(RateLimitingSettings.AuthPolicy)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Answer(
        [FromBody] ChallengeRequest request,
        [FromQuery] string? useCookies,
        [FromServices] AuthenticationAuditor auditor,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(auditor);
        return AnswerCoreAsync(request, useCookies, auditor, cancellationToken);
    }

    /// <summary>
    /// Sends the e-mail code of a pending challenge.
    /// </summary>
    /// <param name="request">The challenge reference.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A confirmation.</returns>
    [HttpPost("two-factor/challenge/email", Name = "auth.two-factor.challenge.email")]
    [EnableRateLimiting(RateLimitingSettings.AuthPolicy)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> SendEmail([FromBody] SendRequest request, CancellationToken cancellationToken) =>
        SendAsync(request, FactorMethods.Email, cancellationToken);

    /// <summary>
    /// Sends the SMS code of a pending challenge.
    /// </summary>
    /// <param name="request">The challenge reference.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A confirmation.</returns>
    [HttpPost("two-factor/challenge/sms", Name = "auth.two-factor.challenge.sms")]
    [EnableRateLimiting(RateLimitingSettings.AuthPolicy)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> SendSms([FromBody] SendRequest request, CancellationToken cancellationToken) =>
        SendAsync(request, FactorMethods.Sms, cancellationToken);

    private async Task<IActionResult> AnswerCoreAsync(ChallengeRequest request, string? useCookies, AuthenticationAuditor auditor, CancellationToken cancellationToken)
    {
        var command = new VerifyTwoFactorChallengeCommand(
            request.ChallengeToken,
            request.Code,
            request.RecoveryCode,
            request.EmailCode,
            request.SmsCode,
            request.Push?.RequestId,
            request.RememberDevice ?? false,
            request.DeviceName);
        var outcome = await VerifyAsync(command, auditor, cancellationToken).ConfigureAwait(false);
        var user = await users.FindByIdAsync(outcome.UserId.ToString("D")).ConfigureAwait(false);
        if (user is null)
        {
            return Unauthorized();
        }

        if (outcome.TrustedDeviceToken is not null)
        {
            Response.Headers[TrustedDeviceHeader] = outcome.TrustedDeviceToken;
        }

        var wantsCookies = outcome.UseCookies || (bool.TryParse(useCookies, out var flag) && flag);
        return await signIn.IssueAsync(user, wantsCookies, "mfa").ConfigureAwait(false);
    }

    private async Task<ChallengeOutcome> VerifyAsync(VerifyTwoFactorChallengeCommand command, AuthenticationAuditor auditor, CancellationToken cancellationToken)
    {
        try
        {
            return await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        }
        catch (Exception exception) when (exception is DomainException or ValidationException)
        {
            await auditor.RecordAsync(AccessEventTypes.MfaChallengeFailed, (null, null), "two_factor", cancellationToken).ConfigureAwait(false);
            throw;
        }
    }

    private async Task<IActionResult> SendAsync(SendRequest request, string method, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new SendChallengeCodeCommand(request.ChallengeToken, method), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, await messages.TranslateAsync("iam.two_factor.code_sent", "A verification code has been sent.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// The push approval part of a challenge answer.
    /// </summary>
    /// <param name="RequestId">The push request identifier.</param>
    public readonly record struct PushAnswer(string? RequestId);

    /// <summary>
    /// The body of a challenge answer.
    /// </summary>
    /// <param name="ChallengeToken">The token returned by the sign-in.</param>
    /// <param name="Code">The authenticator app code.</param>
    /// <param name="RecoveryCode">The recovery code.</param>
    /// <param name="EmailCode">The e-mailed code.</param>
    /// <param name="SmsCode">The SMS code.</param>
    /// <param name="Push">The push approval.</param>
    /// <param name="RememberDevice">Whether to remember this device.</param>
    /// <param name="DeviceName">The device label.</param>
    public readonly record struct ChallengeRequest(
        string? ChallengeToken,
        string? Code,
        string? RecoveryCode,
        string? EmailCode,
        string? SmsCode,
        PushAnswer? Push,
        bool? RememberDevice,
        string? DeviceName);

    /// <summary>
    /// The body of a code request.
    /// </summary>
    /// <param name="ChallengeToken">The token returned by the sign-in.</param>
    public readonly record struct SendRequest(string? ChallengeToken);
}
