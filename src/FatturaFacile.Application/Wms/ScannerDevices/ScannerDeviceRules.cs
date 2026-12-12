// <copyright file="ScannerDeviceRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Wms;
using FluentValidation.Results;

namespace FatturaFacile.Application.Wms.ScannerDevices;

/// <summary>
/// The field rules of a scanning device (the Laravel "ScannerDeviceRequest" and "ScannerHeartbeatRequest").
/// </summary>
public static class ScannerDeviceRules
{
    /// <summary>
    /// Checks the fields shared by the registration and the update.
    /// </summary>
    /// <param name="failures">Where the failures are added.</param>
    /// <param name="body">The fields.</param>
    /// <param name="registering">Whether the device is being registered; the driver is then required and the name optional.</param>
    public static void Check(ICollection<ValidationFailure> failures, IScannerDeviceBody body, bool registering)
    {
        ArgumentNullException.ThrowIfNull(body);
        ContractRules.Text(failures, "name", body.Name, registering ? Presence.Optional : Presence.RequiredWhenSent, ScannerDevice.NameMaxLength);
        ContractRules.OneOf(failures, "vendor_driver", body.VendorDriver, registering ? Presence.Required : Presence.RequiredWhenSent, WmsScannerDrivers.All);
        ContractRules.Text(failures, "model", body.Model, Presence.Optional, ScannerDevice.ModelMaxLength);
        ContractRules.Text(failures, "os_version", body.OsVersion, Presence.Optional, ScannerDevice.VersionMaxLength);
        ContractRules.Text(failures, "app_version", body.AppVersion, Presence.Optional, ScannerDevice.VersionMaxLength);
    }

    /// <summary>
    /// Checks the device id of a registration.
    /// </summary>
    /// <param name="failures">Where the failures are added.</param>
    /// <param name="deviceUid">The device id.</param>
    public static void CheckDeviceUid(ICollection<ValidationFailure> failures, Optional<string?> deviceUid)
    {
        ContractRules.Text(failures, "device_uid", deviceUid, Presence.Required, ScannerDevice.DeviceUidMaxLength);
        if (deviceUid.Value is { Length: > 0 and <= ScannerDevice.DeviceUidMaxLength } text && !text.All(IsDeviceUidCharacter))
        {
            ContractRules.Add(failures, "device_uid", "The device uid field format is invalid.");
        }
    }

    /// <summary>
    /// Checks the status of an update.
    /// </summary>
    /// <param name="failures">Where the failures are added.</param>
    /// <param name="status">The status.</param>
    public static void CheckStatus(ICollection<ValidationFailure> failures, Optional<string?> status) =>
        ContractRules.OneOf(failures, "status", status, Presence.Optional, WmsScannerStatuses.All);

    /// <summary>
    /// Checks the telemetry of a heartbeat.
    /// </summary>
    /// <param name="failures">Where the failures are added.</param>
    /// <param name="command">The heartbeat.</param>
    public static void CheckHeartbeat(ICollection<ValidationFailure> failures, HeartbeatScannerDeviceCommand command)
    {
        ArgumentNullException.ThrowIfNull(command);
        if (command.BatteryLevel.Value is { } battery && (battery < 0 || battery > 100))
        {
            ContractRules.Add(failures, "battery_level", "The battery level field must be between 0 and 100.");
        }

        ContractRules.OneOf(failures, "connectivity", command.Connectivity, Presence.Optional, WmsScannerStatuses.Connectivities);
        ContractRules.Text(failures, "app_version", command.AppVersion, Presence.Optional, ScannerDevice.VersionMaxLength);
        if (WmsJsonRules.ObjectOf(failures, "telemetry", command.Telemetry) is { } telemetry)
        {
            WmsJsonRules.Whole(failures, "telemetry", telemetry, "signal_dbm", -140, 0);
            WmsJsonRules.Whole(failures, "telemetry", telemetry, "queued_events", 0, max: null);
            WmsJsonRules.Whole(failures, "telemetry", telemetry, "free_storage_mb", 0, max: null);
            WmsJsonRules.Text(failures, "telemetry", telemetry, "scanner_status", 40);
        }
    }

    private static bool IsDeviceUidCharacter(char c) => char.IsAsciiLetterOrDigit(c) || c is '.' or '_' or ':' or '-';
}
