// <copyright file="WmsScannerStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// The states of a scanning device and the connectivity it reports.
/// </summary>
public static class WmsScannerStatuses
{
    /// <summary>The device is in service.</summary>
    public const string Active = "active";

    /// <summary>The device is parked.</summary>
    public const string Inactive = "inactive";

    /// <summary>The device is out of service for good.</summary>
    public const string Retired = "retired";

    /// <summary>Gets every device status.</summary>
    public static IReadOnlyList<string> All { get; } = [Active, Inactive, Retired];

    /// <summary>Gets every connectivity a device can report on a heartbeat.</summary>
    public static IReadOnlyList<string> Connectivities { get; } = ["wifi", "cellular", "ethernet", "offline"];
}
