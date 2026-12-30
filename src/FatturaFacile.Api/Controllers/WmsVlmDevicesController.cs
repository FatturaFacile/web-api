// <copyright file="WmsVlmDevicesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Idempotency;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.Wms;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Wms.VlmDevices;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The vertical lift modules (Modula, Kardex, Haenel) of the active company, module "wms" (Laravel "VlmDeviceController"): the
/// registry of the lifts, the rotation of their callback secret and the check of their gateway.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/wms/vlm/devices")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class WmsVlmDevicesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the vertical lift modules by code.</summary>
    /// <param name="warehouseId">The warehouse to keep.</param>
    /// <param name="vendor">The maker to keep.</param>
    /// <param name="status">The status to keep.</param>
    /// <param name="isActive">Whether to keep the lifts switched on or off.</param>
    /// <param name="search">Part of the code or the name.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of lifts, or the distinct values of a column.</returns>
    [HttpGet("", Name = "wms.vlm.devices.index")]
    [ModuleAccess(WmsModule.Key)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<VlmDeviceDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(
        [FromQuery(Name = "warehouse_id")] string? warehouseId,
        [FromQuery(Name = "vendor")] string? vendor,
        [FromQuery(Name = "status")] string? status,
        [FromQuery(Name = "is_active")] string? isActive,
        [FromQuery(Name = "search")] string? search,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListVlmDevicesQuery(GridRequestReader.Read(Request.Query), warehouseId, vendor, status, isActive, search), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("wms.messages.vlm_devices_retrieved", "Vertical lifts", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Registers a vertical lift module with its gateway endpoint. The callback secret is generated and returned once, in
    /// "meta.callback_secret". Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The lift.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the lift.</returns>
    [HttpPost("", Name = "wms.vlm.devices.store")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<VlmDeviceDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateVlmDeviceCommand> validator, CancellationToken cancellationToken)
    {
        var command = await WmsVlmPayload.CreateDeviceAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var created = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.vlm_device_created", "Vertical lift registered successfully", cancellationToken).ConfigureAwait(false);
        var meta = new Dictionary<string, object?>(StringComparer.Ordinal) { ["callback_secret"] = created.CallbackSecret };
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(created.Device, message, meta));
    }

    /// <summary>Reads a vertical lift module.</summary>
    /// <param name="id">The lift.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lift found.</returns>
    [HttpGet("{id:guid}", Name = "wms.vlm.devices.show")]
    [ModuleAccess(WmsModule.Key)]
    [ProducesResponseType<ApiResponse<VlmDeviceDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var device = await mediator.Send(new GetVlmDeviceQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.vlm_device_retrieved", "Vertical lift retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(device, message));
    }

    /// <summary>Changes a vertical lift module; only the fields sent are validated and changed.</summary>
    /// <param name="id">The lift.</param>
    /// <param name="body">The fields to change.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lift found.</returns>
    [HttpPut("{id:guid}", Name = "wms.vlm.devices.update")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<VlmDeviceDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateVlmDeviceCommand> validator, CancellationToken cancellationToken)
    {
        var command = await WmsVlmPayload.UpdateDeviceAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var device = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.vlm_device_updated", "Vertical lift updated successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(device, message));
    }

    /// <summary>Deletes a vertical lift module (a soft delete). A lift with open requests cannot be deleted.</summary>
    /// <param name="id">The lift.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>No content.</returns>
    [HttpDelete("{id:guid}", Name = "wms.vlm.devices.destroy")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteVlmDeviceCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Issues a new callback secret for the lift; the previous one stops working. The secret is returned once.</summary>
    /// <param name="id">The lift.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The new secret and the callback path.</returns>
    [HttpPost("{id:guid}/rotate-secret", Name = "wms.vlm.devices.rotate-secret")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [RedactStoredResponse("callback_secret")]
    [ProducesResponseType<ApiResponse<VlmDeviceSecretDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RotateSecret(Guid id, CancellationToken cancellationToken)
    {
        var secret = await mediator.Send(new RotateVlmDeviceSecretCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.vlm_device_secret_rotated", "Callback secret rotated successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(secret, message));
    }

    /// <summary>Asks the gateway of the lift whether it answers and records the result on the lift.</summary>
    /// <param name="id">The lift.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lift with the result of the check.</returns>
    [HttpPost("{id:guid}/ping", Name = "wms.vlm.devices.ping")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<VlmDeviceDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Ping(Guid id, CancellationToken cancellationToken)
    {
        var device = await mediator.Send(new PingVlmDeviceCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.vlm_device_pinged", "Vertical lift checked", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(device, message));
    }
}
