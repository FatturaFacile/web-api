// <copyright file="ScannerDeviceTerms.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// The changeable terms of a <see cref="ScannerDevice"/>.
/// </summary>
public sealed record ScannerDeviceTerms
{
    /// <summary>Gets the name.</summary>
    public required string Name { get; init; }

    /// <summary>Gets the vendor driver, see <see cref="WmsScannerDrivers"/>.</summary>
    public required string VendorDriver { get; init; }

    /// <summary>Gets the model.</summary>
    public string? Model { get; init; }

    /// <summary>Gets the operating system version.</summary>
    public string? OsVersion { get; init; }

    /// <summary>Gets the app version.</summary>
    public string? AppVersion { get; init; }

    /// <summary>Gets the warehouse the device is assigned to.</summary>
    public Guid? WarehouseId { get; init; }

    /// <summary>Gets the warehouse zone the device is assigned to.</summary>
    public Guid? WarehouseZoneId { get; init; }

    /// <summary>Gets the scanner profile of the device.</summary>
    public Guid? ProfileId { get; init; }

    /// <summary>Gets the operator the device is assigned to.</summary>
    public Guid? AssignedUserId { get; init; }

    /// <summary>Gets the status, see <see cref="WmsScannerStatuses"/>.</summary>
    public string Status { get; init; } = WmsScannerStatuses.Active;
}
