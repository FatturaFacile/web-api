// <copyright file="TwoFactorFactorsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Iam.Factors;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Enrolment of the e-mail and SMS second factors of the signed-in user. The routes use the "email" and "sms"
/// segments: enable (sends a code), send (sends a new code), confirm and remove.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/auth/two-factor/{method:regex(^(email|sms)$)}")]
[Produces("application/json")]
[Authorize]
public sealed class TwoFactorFactorsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Starts the enrolment of a code channel.
    /// </summary>
    /// <param name="method">"email" or "sms".</param>
    /// <param name="request">The password confirmation and, for SMS, the phone number.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The pending state.</returns>
    [HttpPost("enable", Name = "auth.two-factor.factor.enable")]
    [EnableRateLimiting(RateLimitingSettings.AuthPolicy)]
    [ProducesResponseType<ApiResponse<FactorEnrolmentDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Enable(string method, [FromBody] EnableRequest request, CancellationToken cancellationToken)
    {
        var dto = await mediator.Send(new BeginFactorEnrolmentCommand(method, request.CurrentPassword, request.Phone), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(dto, await messages.TranslateAsync("iam.two_factor.factor_setup_started", "A verification code has been sent. Confirm it to enable the second factor.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Sends a new code to the signed-in user.
    /// </summary>
    /// <param name="method">"email" or "sms".</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The state of the factor.</returns>
    [HttpPost("send", Name = "auth.two-factor.factor.send")]
    [EnableRateLimiting(RateLimitingSettings.AuthPolicy)]
    [ProducesResponseType<ApiResponse<FactorEnrolmentDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Send(string method, CancellationToken cancellationToken)
    {
        var dto = await mediator.Send(new SendFactorCodeCommand(method), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(dto, await messages.TranslateAsync("iam.two_factor.code_sent", "A verification code has been sent.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Confirms a code channel with the code that was sent.
    /// </summary>
    /// <param name="method">"email" or "sms".</param>
    /// <param name="request">The code.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The enabled state.</returns>
    [HttpPost("confirm", Name = "auth.two-factor.factor.confirm")]
    [EnableRateLimiting(RateLimitingSettings.AuthPolicy)]
    [ProducesResponseType<ApiResponse<FactorEnrolmentDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Confirm(string method, [FromBody] TwoFactorController.CodeRequest request, CancellationToken cancellationToken)
    {
        var dto = await mediator.Send(new ConfirmFactorEnrolmentCommand(method, request.Code), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(dto, await messages.TranslateAsync("iam.two_factor.factor_enabled", "The second factor was enabled.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Removes a code channel.
    /// </summary>
    /// <param name="method">"email" or "sms".</param>
    /// <param name="request">Any valid second factor answer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The disabled state.</returns>
    [HttpDelete("", Name = "auth.two-factor.factor.destroy")]
    [EnableRateLimiting(RateLimitingSettings.AuthPolicy)]
    [ProducesResponseType<ApiResponse<FactorEnrolmentDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Remove(string method, [FromBody] RemoveRequest request, CancellationToken cancellationToken)
    {
        var dto = await mediator.Send(new RemoveFactorCommand(method, request.Code, request.RecoveryCode, request.EmailCode, request.SmsCode), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(dto, await messages.TranslateAsync("iam.two_factor.factor_disabled", "The second factor was disabled.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// The body of an enrolment start.
    /// </summary>
    /// <param name="CurrentPassword">The current password.</param>
    /// <param name="Phone">The phone number (SMS only).</param>
    public readonly record struct EnableRequest(string? CurrentPassword, string? Phone);

    /// <summary>
    /// The body of a factor removal.
    /// </summary>
    /// <param name="Code">The authenticator app code.</param>
    /// <param name="RecoveryCode">The recovery code.</param>
    /// <param name="EmailCode">The e-mailed code.</param>
    /// <param name="SmsCode">The SMS code.</param>
    public readonly record struct RemoveRequest(string? Code, string? RecoveryCode, string? EmailCode, string? SmsCode);
}
