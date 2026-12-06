// <copyright file="TwoFactorController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Iam.TwoFactor;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Second factor management of the signed-in user: authenticator app (TOTP), recovery codes and trusted devices. The
/// "2fa/totp" routes are aliases of the "two-factor" ones.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/auth")]
[Produces("application/json")]
[Authorize]
public sealed class TwoFactorController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Gets the second factor status.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The status.</returns>
    [HttpGet("two-factor", Name = "auth.two-factor.status")]
    [ProducesResponseType<ApiResponse<TwoFactorStatusDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Status(CancellationToken cancellationToken)
    {
        var status = await mediator.Send(new GetTwoFactorStatusQuery(), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(status, await Text("iam.two_factor.status", "Two-factor status retrieved successfully.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Starts the enrolment of an authenticator app.
    /// </summary>
    /// <param name="request">The current password.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The secret and the otpauth URL.</returns>
    [HttpPost("two-factor/enable", Name = "auth.two-factor.enable")]
    [HttpPost("2fa/totp", Name = "api.v1.iam.2fa.totp.enable")]
    [EnableRateLimiting(RateLimitingSettings.AuthPolicy)]
    [ProducesResponseType<ApiResponse<TwoFactorSetupDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Enable([FromBody] PasswordConfirmationRequest request, CancellationToken cancellationToken)
    {
        var setup = await mediator.Send(new BeginTwoFactorSetupCommand(request.CurrentPassword), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(setup, await Text("iam.two_factor.setup_started", "Two-factor setup started. Confirm it with a code from your authenticator app.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Confirms the pending authenticator and enables the second factor.
    /// </summary>
    /// <param name="request">The code.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The recovery codes.</returns>
    [HttpPost("two-factor/confirm", Name = "auth.two-factor.confirm")]
    [HttpPost("2fa/totp/confirm", Name = "api.v1.iam.2fa.totp.confirm")]
    [EnableRateLimiting(RateLimitingSettings.AuthPolicy)]
    [ProducesResponseType<ApiResponse<RecoveryCodesDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Confirm([FromBody] CodeRequest request, CancellationToken cancellationToken)
    {
        var codes = await mediator.Send(new ConfirmTwoFactorCommand(request.Code), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(codes, await Text("iam.two_factor.enabled", "Two-factor authentication enabled.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Disables the second factor.
    /// </summary>
    /// <param name="request">The TOTP or recovery code.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The status.</returns>
    [HttpPost("two-factor/disable", Name = "auth.two-factor.disable")]
    [HttpDelete("2fa/totp", Name = "api.v1.iam.2fa.totp.disable")]
    [EnableRateLimiting(RateLimitingSettings.AuthPolicy)]
    [ProducesResponseType<ApiResponse<TwoFactorStatusDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Disable([FromBody] DisableRequest request, CancellationToken cancellationToken)
    {
        var status = await mediator.Send(new DisableTwoFactorCommand(request.Code, request.RecoveryCode), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(status, await Text("iam.two_factor.disabled", "Two-factor authentication disabled.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Replaces the recovery codes.
    /// </summary>
    /// <param name="request">The current password.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The new recovery codes.</returns>
    [HttpPost("two-factor/recovery-codes", Name = "auth.two-factor.recovery-codes")]
    [EnableRateLimiting(RateLimitingSettings.AuthPolicy)]
    [ProducesResponseType<ApiResponse<RecoveryCodesDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> RecoveryCodes([FromBody] PasswordConfirmationRequest request, CancellationToken cancellationToken)
    {
        var codes = await mediator.Send(new RegenerateRecoveryCodesCommand(request.CurrentPassword), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(codes, await Text("iam.two_factor.recovery_codes_regenerated", "Recovery codes regenerated. Store them in a safe place.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Lists the trusted devices.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The devices.</returns>
    [HttpGet("two-factor/trusted-devices", Name = "auth.two-factor.trusted-devices.index")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<TrustedDeviceDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> TrustedDevices(CancellationToken cancellationToken)
    {
        var devices = await mediator.Send(new ListTrustedDevicesQuery(), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(devices, await Text("iam.two_factor.trusted_devices.listed", "Trusted devices retrieved successfully.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Revokes every trusted device.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number of devices revoked.</returns>
    [HttpDelete("two-factor/trusted-devices", Name = "auth.two-factor.trusted-devices.destroy-all")]
    [ProducesResponseType<ApiResponse<RevokedCountDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> RevokeAll(CancellationToken cancellationToken)
    {
        var revoked = await mediator.Send(new RevokeAllTrustedDevicesCommand(), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(new RevokedCountDto(revoked), await Text("iam.two_factor.trusted_devices.revoked", "Trusted devices revoked.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Revokes one trusted device.
    /// </summary>
    /// <param name="id">The device identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An envelope without data.</returns>
    [HttpDelete("two-factor/trusted-devices/{id:guid}", Name = "auth.two-factor.trusted-devices.destroy")]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Revoke(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new RevokeTrustedDeviceCommand(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, await Text("iam.two_factor.trusted_devices.device_revoked", "Trusted device revoked.", cancellationToken).ConfigureAwait(false)));
    }

    private Task<string> Text(string key, string fallback, CancellationToken cancellationToken) =>
        messages.TranslateAsync(key, fallback, cancellationToken);

    /// <summary>
    /// Body of the requests that confirm the current password.
    /// </summary>
    /// <param name="CurrentPassword">The current password.</param>
    public readonly record struct PasswordConfirmationRequest(string? CurrentPassword);

    /// <summary>
    /// Body of the requests that carry one code.
    /// </summary>
    /// <param name="Code">The code.</param>
    public readonly record struct CodeRequest(string? Code);

    /// <summary>
    /// Body of the second factor disable.
    /// </summary>
    /// <param name="Code">The TOTP code.</param>
    /// <param name="RecoveryCode">The recovery code.</param>
    public readonly record struct DisableRequest(string? Code, string? RecoveryCode);

    /// <summary>
    /// The number of items a bulk revocation removed.
    /// </summary>
    /// <param name="Revoked">The count.</param>
    public readonly record struct RevokedCountDto(int Revoked);
}
