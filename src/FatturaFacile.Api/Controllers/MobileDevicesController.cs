// <copyright file="MobileDevicesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Mobile;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Mobile.Common;
using FatturaFacile.Application.Mobile.Devices;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The devices of the mobile app: registration, push token, biometric status, offline cache manifest, lost phone revocation and
/// the acknowledgement of the remote wipe. The device the request comes from is the one bound to the session of the access token,
/// else the one named in the "X-Device-Id" header.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/mobile")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class MobileDevicesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Administrators: lists the devices of the company, the most recently active first. Filter by "user_id"; the grid protocol pages it.
    /// </summary>
    /// <param name="userId">The user whose devices to list.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page of devices.</returns>
    [HttpGet("admin/devices", Name = "mobile.admin.devices.index")]
    [ModuleAccess(MobileModule.DevicesAdmin)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<MobileDeviceDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> AdminIndex([FromQuery(Name = "user_id")] string? userId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListTenantDevicesQuery(GridRequestReader.Read(Request.Query, 50), string.IsNullOrWhiteSpace(userId) ? null : userId), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("mobile.messages.listed", "List retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Lists the devices registered by the signed-in user, the most recently active first.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The devices of the user.</returns>
    [HttpGet("devices", Name = "mobile.devices.index")]
    [ModuleAccess(MobileModule.Name)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<MobileDeviceDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var devices = await mediator.Send(new ListMyDevicesQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("mobile.messages.loaded", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(devices, message));
    }

    /// <summary>
    /// Registers the device the current token is used from, for the tokens issued by the classic login. Send an "Idempotency-Key"
    /// header to make retries safe.
    /// </summary>
    /// <param name="body">The fields of the device.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The device.</returns>
    [HttpPost("devices", Name = "mobile.devices.register")]
    [ModuleAccess(MobileModule.Name, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<MobileDeviceDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Register([FromBody] JsonElement body, [FromServices] IValidator<RegisterDeviceCommand> validator, CancellationToken cancellationToken)
    {
        var command = await MobilePayload.RegisterDeviceAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var device = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("mobile.messages.device_registered", "Device registered", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(device, message));
    }

    /// <summary>Records whether the biometric unlock is enrolled on the current device; a request without a registered device is a 428.</summary>
    /// <param name="body">The "biometric_enrolled" flag.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The device.</returns>
    [HttpPut("devices/current/biometric", Name = "mobile.devices.biometric")]
    [ModuleAccess(MobileModule.Name, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<MobileDeviceDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status428PreconditionRequired)]
    public async Task<IActionResult> UpdateBiometric([FromBody] JsonElement body, [FromServices] IValidator<UpdateBiometricCommand> validator, CancellationToken cancellationToken)
    {
        var command = await MobilePayload.UpdateBiometricAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var device = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("mobile.messages.biometric_updated", "Biometric status updated", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(device, message));
    }

    /// <summary>Gets what the current device reports to hold offline; an unknown device gets an empty manifest.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The manifest entries.</returns>
    [HttpGet("devices/current/manifest", Name = "mobile.devices.manifest")]
    [ModuleAccess(MobileModule.Name)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ManifestEntryDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Manifest(CancellationToken cancellationToken)
    {
        var entries = await mediator.Send(new GetManifestQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("mobile.messages.loaded", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(entries, message));
    }

    /// <summary>The app reports what it holds offline ("entities": entity_name, last_synced_at, record_count, storage_bytes).</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The manifest entries of the device.</returns>
    [HttpPut("devices/current/manifest", Name = "mobile.devices.manifest.update")]
    [ModuleAccess(MobileModule.Name, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ManifestEntryDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status428PreconditionRequired)]
    public async Task<IActionResult> UpdateManifest([FromBody] JsonElement body, [FromServices] IValidator<UpdateManifestCommand> validator, CancellationToken cancellationToken)
    {
        var command = await MobilePayload.UpdateManifestAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var entries = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("mobile.messages.manifest_updated", "Manifest updated", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(entries, message));
    }

    /// <summary>Stores the FCM or APNs push token of the current device; a request without a registered device is a 428.</summary>
    /// <param name="body">The "push_token", the "push_provider" and the "app_version".</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The device.</returns>
    [HttpPut("devices/current/push-token", Name = "mobile.devices.push-token")]
    [ModuleAccess(MobileModule.Name, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<MobileDeviceDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status428PreconditionRequired)]
    public async Task<IActionResult> UpdatePushToken([FromBody] JsonElement body, [FromServices] IValidator<UpdatePushTokenCommand> validator, CancellationToken cancellationToken)
    {
        var command = await MobilePayload.UpdatePushTokenAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var device = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("mobile.messages.push_token_registered", "Push token registered", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(device, message));
    }

    /// <summary>
    /// Called by a revoked device once its offline cache has been erased: the device session is closed. A revoked device may still
    /// call it, all the other routes refuse it.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A confirmation.</returns>
    [HttpPost("devices/current/wipe-ack", Name = "mobile.devices.wipe-ack")]
    [ModuleAccess(MobileModule.Name, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> WipeAck(CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new AcknowledgeWipeCommand(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("mobile.messages.wipe_acknowledged", "Wipe acknowledged; session closed", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }

    /// <summary>
    /// Lost phone: the owner revokes one of the devices; administrators can revoke any device of the company. A local cache wipe is
    /// requested.
    /// </summary>
    /// <param name="id">The device session.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The revoked device.</returns>
    [HttpDelete("devices/{id:guid}", Name = "mobile.devices.revoke")]
    [ModuleAccess(MobileModule.Name, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<MobileDeviceDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Revoke(Guid id, CancellationToken cancellationToken)
    {
        var device = await mediator.Send(new RevokeDeviceCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("mobile.messages.device_revoked", "Device revoked; local cache wipe requested", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(device, message));
    }
}
