// <copyright file="PasswordsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Iam.Passwords;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Password reset, password change and password policy endpoints of the authentication module.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/auth")]
[Produces("application/json")]
public sealed class PasswordsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Requests a password reset link (also the "resend" route); the answer is the same for every address.
    /// </summary>
    /// <param name="request">The address.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An envelope without data.</returns>
    [HttpPost("forgot-password", Name = "auth.forgot-password")]
    [HttpPost("resend-reset-password-email", Name = "auth.resend-reset-password-email")]
    [AllowAnonymous]
    [EnableRateLimiting(RateLimitingSettings.AuthPolicy)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Forgot([FromBody] EmailRequest request, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new RequestPasswordResetCommand(request.Email ?? string.Empty), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, await Text("iam.password_reset.requested", "If the account exists, a password reset link has been sent.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Checks that a password reset token can still be redeemed.
    /// </summary>
    /// <param name="token">The token of the reset link.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An envelope without data; 400 for an invalid token and 410 for an expired one.</returns>
    [HttpGet("validate-reset-token", Name = "auth.validate-reset-token")]
    [AllowAnonymous]
    [EnableRateLimiting(RateLimitingSettings.AuthPolicy)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status410Gone)]
    public async Task<IActionResult> ValidateToken([FromQuery] string? token, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new ValidateResetTokenQuery(token), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, await Text("iam.password_reset.token_valid", "The password reset link is valid.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Sets a new password with the token of a reset link.
    /// </summary>
    /// <param name="request">The token and the new password.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An envelope without data.</returns>
    [HttpPost("reset-password", Name = "auth.reset-password")]
    [AllowAnonymous]
    [EnableRateLimiting(RateLimitingSettings.AuthPolicy)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status410Gone)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Reset([FromBody] ResetPasswordRequest request, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new ResetPasswordCommand(request.Token, request.Password, request.PasswordConfirmation), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, await Text("iam.password_reset.updated", "Password updated successfully.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Changes the password of the signed-in user.
    /// </summary>
    /// <param name="request">The current and the new password, and the second factor code when enabled.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An envelope without data.</returns>
    [HttpPut("password", Name = "auth.password.update")]
    [Authorize]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Change([FromBody] ChangePasswordRequest request, CancellationToken cancellationToken)
    {
        var command = new ChangePasswordCommand(request.CurrentPassword, request.Password, request.PasswordConfirmation, request.Code, request.RecoveryCode);
        _ = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, await Text("iam.password_change.changed", "Password changed successfully.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Gets the password rules of the signed-in user.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rules.</returns>
    [HttpGet("password-policy", Name = "auth.password-policy")]
    [Authorize]
    [ProducesResponseType<ApiResponse<PasswordPolicyDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Policy(CancellationToken cancellationToken)
    {
        var policy = await mediator.Send(new GetPasswordPolicyQuery(), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(policy, await Text("iam.password_policy.retrieved", "Password policy retrieved successfully.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Evaluates a candidate password against the rules of a tenant without storing it.
    /// </summary>
    /// <param name="request">The candidate password.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The checklist and the strength.</returns>
    [HttpPost("password-policy/check", Name = "auth.password-policy.check")]
    [AllowAnonymous]
    [EnableRateLimiting(RateLimitingSettings.AuthPolicy)]
    [ProducesResponseType<ApiResponse<PasswordCheck>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Check([FromBody] CheckPasswordRequest request, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CheckPasswordPolicyQuery(request.Password, request.TenantId, request.Email), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await Text("iam.password_policy.checked", "Password evaluated.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Gets the public password rules of a tenant (the defaults without a tenant).
    /// </summary>
    /// <param name="tenantId">The tenant, optional.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rules.</returns>
    [HttpGet("password-policy/rules", Name = "auth.password-policy.rules")]
    [AllowAnonymous]
    [EnableRateLimiting(RateLimitingSettings.AuthPolicy)]
    [ProducesResponseType<ApiResponse<PasswordPolicyDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Rules([FromQuery(Name = "tenant_id")] Guid? tenantId, CancellationToken cancellationToken)
    {
        var rules = await mediator.Send(new GetPasswordRulesQuery(tenantId), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(rules, await Text("iam.password_policy.retrieved", "Password policy retrieved successfully.", cancellationToken).ConfigureAwait(false)));
    }

    private Task<string> Text(string key, string fallback, CancellationToken cancellationToken) =>
        messages.TranslateAsync(key, fallback, cancellationToken);

    /// <summary>
    /// Body of the requests that carry an e-mail address.
    /// </summary>
    /// <param name="Email">The e-mail address.</param>
    public readonly record struct EmailRequest(string? Email);

    /// <summary>
    /// Body of the password reset.
    /// </summary>
    /// <param name="Token">The token of the reset link.</param>
    /// <param name="Password">The new password.</param>
    /// <param name="PasswordConfirmation">The repeated password.</param>
    public readonly record struct ResetPasswordRequest(string? Token, string? Password, string? PasswordConfirmation);

    /// <summary>
    /// Body of the password change.
    /// </summary>
    /// <param name="CurrentPassword">The current password.</param>
    /// <param name="Password">The new password.</param>
    /// <param name="PasswordConfirmation">The repeated password.</param>
    /// <param name="Code">The TOTP code.</param>
    /// <param name="RecoveryCode">The recovery code.</param>
    public readonly record struct ChangePasswordRequest(string? CurrentPassword, string? Password, string? PasswordConfirmation, string? Code, string? RecoveryCode);

    /// <summary>
    /// Body of the password policy check.
    /// </summary>
    /// <param name="Password">The candidate password.</param>
    /// <param name="TenantId">The tenant whose rules apply.</param>
    /// <param name="Email">The e-mail address of the user.</param>
    public readonly record struct CheckPasswordRequest(string? Password, Guid? TenantId, string? Email);
}
