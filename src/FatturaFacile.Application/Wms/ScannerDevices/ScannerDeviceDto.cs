// <copyright file="ScannerDeviceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using FatturaFacile.Application.Wms.Common;

namespace FatturaFacile.Application.Wms.ScannerDevices;

/// <summary>
/// A scanning device with its profile, assignment and the telemetry of its last heartbeat (Laravel "ScannerDeviceResource").
/// </summary>
/// <param name="Id">The device.</param>
/// <param name="DeviceUid">The unique id of the terminal.</param>
/// <param name="Name">The name.</param>
/// <param name="VendorDriver">The vendor driver.</param>
/// <param name="Model">The model.</param>
/// <param name="OsVersion">The operating system version.</param>
/// <param name="AppVersion">The app version.</param>
/// <param name="Status">The status: "active", "inactive" or "retired".</param>
/// <param name="WarehouseId">The warehouse the device is assigned to.</param>
/// <param name="WarehouseZoneId">The warehouse zone the device is assigned to.</param>
/// <param name="ProfileId">The scanner profile.</param>
/// <param name="AssignedUserId">The operator the device is assigned to.</param>
/// <param name="BatteryLevel">The battery level in percent.</param>
/// <param name="IsCharging">Whether the device is charging.</param>
/// <param name="Connectivity">The reported connectivity.</param>
/// <param name="IsOnline">Whether the device reported within the last minutes.</param>
/// <param name="LastIp">The IP address of the last contact.</param>
/// <param name="RegisteredAt">When the device registered.</param>
/// <param name="LastHeartbeatAt">When the device last reported.</param>
/// <param name="Telemetry">The free-form telemetry.</param>
/// <param name="Profile">The profile in brief.</param>
/// <param name="Warehouse">The warehouse in brief.</param>
public sealed record ScannerDeviceDto(
    Guid Id,
    string DeviceUid,
    string Name,
    string VendorDriver,
    string? Model,
    string? OsVersion,
    string? AppVersion,
    string Status,
    Guid? WarehouseId,
    Guid? WarehouseZoneId,
    Guid? ProfileId,
    Guid? AssignedUserId,
    int? BatteryLevel,
    bool IsCharging,
    string? Connectivity,
    bool IsOnline,
    string? LastIp,
    DateTime? RegisteredAt,
    DateTime? LastHeartbeatAt,
    JsonNode Telemetry,
    WmsRefDto? Profile,
    WmsRefDto? Warehouse);
