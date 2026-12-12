// <copyright file="ScannerHeartbeat.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// The telemetry a device reports on a heartbeat; a value that is not sent keeps the one stored.
/// </summary>
/// <param name="BatteryLevel">The battery level in percent.</param>
/// <param name="IsCharging">Whether the device is charging.</param>
/// <param name="Connectivity">The connectivity, see <see cref="WmsScannerStatuses.Connectivities"/>.</param>
/// <param name="AppVersion">The app version.</param>
/// <param name="TelemetryJson">The free-form details, a JSON object.</param>
public sealed record ScannerHeartbeat(int? BatteryLevel, bool? IsCharging, string? Connectivity, string? AppVersion, string? TelemetryJson);
