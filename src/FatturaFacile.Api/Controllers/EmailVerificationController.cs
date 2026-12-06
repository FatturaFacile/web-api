// <copyright file="EmailVerificationController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Iam.Verification;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// E-mail address verification endpoints.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/auth")]
[Produces("application/json")]
[AllowAnonymous]
[EnableRateLimiting(RateLimitingSettings.AuthPolicy)]
public sealed class EmailVerificationController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Sends the verification link again; the answer is the same for every address.
    /// </summary>
    /// <param name="request">The address.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An envelope without data.</returns>
    [HttpPost("resend-verification-email", Name = "auth.resend-verification-email")]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status202Accepted)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Resend([FromBody] PasswordsController.EmailRequest request, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new ResendVerificationEmailCommand(request.Email), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("iam.registration.resent", "If the account exists and is not verified, a new verification link has been sent.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status202Accepted, ApiResponse.Success<object>(data: null, message));
    }

    /// <summary>
    /// Verifies an e-mail address with the token of the verification link.
    /// </summary>
    /// <param name="token">The token of the link.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An envelope without data; 400 for an invalid token and 410 for an expired one.</returns>
    [HttpGet("verify-email", Name = "auth.verify-email")]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status410Gone)]
    public async Task<IActionResult> Verify([FromQuery] string? token, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new VerifyEmailCommand(token), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("iam.registration.verified", "Email address verified successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }
}
