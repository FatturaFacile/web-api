// <copyright file="WmsScanningPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Wms.ScannerDevices;
using FatturaFacile.Application.Wms.ScannerProfiles;
using FatturaFacile.Application.Wms.ScanSync;
using FluentValidation;

namespace FatturaFacile.Api.Wms;

/// <summary>
/// Reads the JSON bodies of the scanning forms (profiles, devices and sync settings), reporting values of the wrong type with the
/// validation errors.
/// </summary>
public static class WmsScanningPayload
{
    /// <summary>Reads a new scanner profile.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateScannerProfileCommand> CreateProfileAsync(JsonElement body, IValidator<CreateScannerProfileCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateScannerProfileCommand
        {
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadString(body, "name"),
            VendorDriver = reader.ReadString(body, "vendor_driver"),
            Description = reader.ReadString(body, "description"),
            Config = reader.ReadStructure(body, "config"),
            Symbologies = reader.ReadStringList(body, "symbologies"),
            FeedbackRules = reader.ReadStructure(body, "feedback_rules"),
            Wedge = reader.ReadStructure(body, "wedge"),
            ConflictPolicy = reader.ReadString(body, "conflict_policy"),
            IsDefault = reader.ReadBoolean(body, "is_default"),
            IsActive = reader.ReadBoolean(body, "is_active"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the change of a scanner profile.</summary>
    /// <param name="id">The profile.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateScannerProfileCommand> UpdateProfileAsync(Guid id, JsonElement body, IValidator<UpdateScannerProfileCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateScannerProfileCommand(id)
        {
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadString(body, "name"),
            VendorDriver = reader.ReadString(body, "vendor_driver"),
            Description = reader.ReadString(body, "description"),
            Config = reader.ReadStructure(body, "config"),
            Symbologies = reader.ReadStringList(body, "symbologies"),
            FeedbackRules = reader.ReadStructure(body, "feedback_rules"),
            Wedge = reader.ReadStructure(body, "wedge"),
            ConflictPolicy = reader.ReadString(body, "conflict_policy"),
            IsDefault = reader.ReadBoolean(body, "is_default"),
            IsActive = reader.ReadBoolean(body, "is_active"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the registration of a scanning device.</summary>
    /// <param name="body">The body.</param>
    /// <param name="clientIp">The IP address of the terminal.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RegisterScannerDeviceCommand> RegisterDeviceAsync(JsonElement body, string? clientIp, IValidator<RegisterScannerDeviceCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RegisterScannerDeviceCommand
        {
            ClientIp = clientIp,
            DeviceUid = reader.ReadString(body, "device_uid"),
            Name = reader.ReadString(body, "name"),
            VendorDriver = reader.ReadString(body, "vendor_driver"),
            Model = reader.ReadString(body, "model"),
            OsVersion = reader.ReadString(body, "os_version"),
            AppVersion = reader.ReadString(body, "app_version"),
            WarehouseId = reader.ReadGuid(body, "warehouse_id"),
            WarehouseZoneId = reader.ReadGuid(body, "warehouse_zone_id"),
            ProfileId = reader.ReadGuid(body, "profile_id"),
            AssignedUserId = reader.ReadGuid(body, "assigned_user_id"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the change of a scanning device.</summary>
    /// <param name="id">The device.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateScannerDeviceCommand> UpdateDeviceAsync(Guid id, JsonElement body, IValidator<UpdateScannerDeviceCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateScannerDeviceCommand(id)
        {
            Name = reader.ReadString(body, "name"),
            VendorDriver = reader.ReadString(body, "vendor_driver"),
            Model = reader.ReadString(body, "model"),
            OsVersion = reader.ReadString(body, "os_version"),
            AppVersion = reader.ReadString(body, "app_version"),
            WarehouseId = reader.ReadGuid(body, "warehouse_id"),
            WarehouseZoneId = reader.ReadGuid(body, "warehouse_zone_id"),
            ProfileId = reader.ReadGuid(body, "profile_id"),
            AssignedUserId = reader.ReadGuid(body, "assigned_user_id"),
            Status = reader.ReadString(body, "status"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the heartbeat of a scanning device.</summary>
    /// <param name="id">The device.</param>
    /// <param name="body">The body.</param>
    /// <param name="clientIp">The IP address of the terminal.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<HeartbeatScannerDeviceCommand> HeartbeatAsync(Guid id, JsonElement body, string? clientIp, IValidator<HeartbeatScannerDeviceCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new HeartbeatScannerDeviceCommand(id)
        {
            ClientIp = clientIp,
            BatteryLevel = reader.ReadInt(body, "battery_level"),
            IsCharging = reader.ReadBoolean(body, "is_charging"),
            Connectivity = reader.ReadString(body, "connectivity"),
            AppVersion = reader.ReadString(body, "app_version"),
            Telemetry = reader.ReadStructure(body, "telemetry"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the offline sync settings.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateScanSyncSettingsCommand> SyncSettingsAsync(JsonElement body, IValidator<UpdateScanSyncSettingsCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateScanSyncSettingsCommand
        {
            ConflictPolicy = reader.ReadString(body, "conflict_policy"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
