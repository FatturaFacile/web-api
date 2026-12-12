// <copyright file="HeartbeatScannerDeviceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.ScannerDevices;

/// <summary>
/// Stores the telemetry of a device ("POST /api/v1/wms/devices/{id}/heartbeat"): battery, charging state, connectivity, app
/// version and free-form details.
/// </summary>
/// <param name="ScannerDeviceId">The device.</param>
public sealed record HeartbeatScannerDeviceCommand(Guid ScannerDeviceId) : ICommand<ScannerDeviceDto>, ITransactionalRequest
{
    /// <summary>Gets the IP address the request came from.</summary>
    public string? ClientIp { get; init; }

    /// <summary>Gets the battery level in percent.</summary>
    public Optional<int?> BatteryLevel { get; init; }

    /// <summary>Gets whether the device is charging.</summary>
    public Optional<bool?> IsCharging { get; init; }

    /// <summary>Gets the connectivity.</summary>
    public Optional<string?> Connectivity { get; init; }

    /// <summary>Gets the app version.</summary>
    public Optional<string?> AppVersion { get; init; }

    /// <summary>Gets the free-form details.</summary>
    public Optional<JsonElement?> Telemetry { get; init; }
}
