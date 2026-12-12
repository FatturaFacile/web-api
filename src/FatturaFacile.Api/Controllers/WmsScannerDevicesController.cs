// <copyright file="WmsScannerDevicesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.Wms;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Wms.ScannerDevices;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The registry of scanning devices, module "wms" (Laravel "ScannerDeviceController"): registration, heartbeat telemetry,
/// assignment and the provisioning profile each terminal loads to configure itself.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/wms/devices")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class WmsScannerDevicesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the registered scanning devices by name.</summary>
    /// <param name="warehouseId">The warehouse to keep.</param>
    /// <param name="vendorDriver">The driver to keep.</param>
    /// <param name="status">The status to keep.</param>
    /// <param name="search">Part of the name or the device id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of devices, or the distinct values of a column.</returns>
    [HttpGet("", Name = "wms.devices.index")]
    [ModuleAccess(WmsModule.Key)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ScannerDeviceDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(
        [FromQuery(Name = "warehouse_id")] string? warehouseId,
        [FromQuery(Name = "vendor_driver")] string? vendorDriver,
        [FromQuery(Name = "status")] string? status,
        [FromQuery(Name = "search")] string? search,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListScannerDevicesQuery(GridRequestReader.Read(Request.Query), warehouseId, vendorDriver, status, search), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("wms.messages.scanner_devices_retrieved", "Scanner devices", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Registers a terminal by its unique device id, or refreshes the record of one already known (assignments are kept). A device
    /// without a profile gets the default profile of its driver.
    /// </summary>
    /// <param name="body">The device.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The registered device.</returns>
    [HttpPost("register", Name = "wms.devices.register")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ScannerDeviceDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Register([FromBody] JsonElement body, [FromServices] IValidator<RegisterScannerDeviceCommand> validator, CancellationToken cancellationToken)
    {
        var command = await WmsScanningPayload.RegisterDeviceAsync(body, HttpContext.Connection.RemoteIpAddress?.ToString(), validator, cancellationToken).ConfigureAwait(false);
        var device = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.scanner_device_registered", "Scanner device registered successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(device, message));
    }

    /// <summary>Reads a scanning device with its profile and last telemetry.</summary>
    /// <param name="id">The device.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The device with its profile and warehouse.</returns>
    [HttpGet("{id:guid}", Name = "wms.devices.show")]
    [ModuleAccess(WmsModule.Key)]
    [ProducesResponseType<ApiResponse<ScannerDeviceDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var device = await mediator.Send(new GetScannerDeviceQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.scanner_device_retrieved", "Scanner device retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(device, message));
    }

    /// <summary>Changes the name, warehouse, zone, profile, operator assignment or status of a device.</summary>
    /// <param name="id">The device.</param>
    /// <param name="body">The fields to change.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The device with its profile and warehouse.</returns>
    [HttpPut("{id:guid}", Name = "wms.devices.update")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ScannerDeviceDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateScannerDeviceCommand> validator, CancellationToken cancellationToken)
    {
        var command = await WmsScanningPayload.UpdateDeviceAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var device = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.scanner_device_updated", "Scanner device updated successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(device, message));
    }

    /// <summary>Removes a device from the registry; its scan history stays.</summary>
    /// <param name="id">The device.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>No content.</returns>
    [HttpDelete("{id:guid}", Name = "wms.devices.destroy")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteScannerDeviceCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Stores the telemetry of a device: battery, charging state, connectivity, app version and free-form details.</summary>
    /// <param name="id">The device.</param>
    /// <param name="body">The telemetry.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The device after the heartbeat.</returns>
    [HttpPost("{id:guid}/heartbeat", Name = "wms.devices.heartbeat")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ScannerDeviceDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Heartbeat(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<HeartbeatScannerDeviceCommand> validator, CancellationToken cancellationToken)
    {
        var command = await WmsScanningPayload.HeartbeatAsync(id, body, HttpContext.Connection.RemoteIpAddress?.ToString(), validator, cancellationToken).ConfigureAwait(false);
        var device = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.scanner_device_heartbeat", "Heartbeat stored", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(device, message));
    }

    /// <summary>
    /// Builds the configuration payload that sets the terminal up: the Zebra DataWedge SET_CONFIG profile, the Honeywell data collection
    /// claim, the Datalogic DecodeWedge settings, the UHF RFID reader settings, the camera settings or the keyboard wedge settings.
    /// </summary>
    /// <param name="id">The device.</param>
    /// <param name="download">"1" or "true" to receive the payload as a JSON file.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The provisioning payload, or the payload as a file.</returns>
    [HttpGet("{id:guid}/provisioning", Name = "wms.devices.provisioning")]
    [ModuleAccess(WmsModule.Key)]
    [ProducesResponseType<ApiResponse<ScannerProvisioningDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Provisioning(Guid id, [FromQuery(Name = "download")] string? download, CancellationToken cancellationToken)
    {
        var provisioning = await mediator.Send(new GetScannerDeviceProvisioningQuery(id), cancellationToken).ConfigureAwait(false);
        if (string.Equals(download, "1", StringComparison.Ordinal) || string.Equals(download, "true", StringComparison.OrdinalIgnoreCase))
        {
            var file = Encoding.UTF8.GetBytes(provisioning.Payload.ToJsonString(new JsonSerializerOptions { WriteIndented = true }));
            return File(file, "application/json", provisioning.Filename);
        }

        var message = await messages.TranslateAsync("wms.messages.scanner_device_provisioning_retrieved", "Provisioning profile retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(provisioning, message));
    }
}
