// <copyright file="IScannerDeviceBody.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.ScannerDevices;

/// <summary>
/// The fields shared by the registration and the update of a scanning device.
/// </summary>
public interface IScannerDeviceBody
{
    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; }

    /// <summary>Gets the vendor driver.</summary>
    public Optional<string?> VendorDriver { get; }

    /// <summary>Gets the model.</summary>
    public Optional<string?> Model { get; }

    /// <summary>Gets the operating system version.</summary>
    public Optional<string?> OsVersion { get; }

    /// <summary>Gets the app version.</summary>
    public Optional<string?> AppVersion { get; }

    /// <summary>Gets the warehouse the device is assigned to.</summary>
    public Optional<Guid?> WarehouseId { get; }

    /// <summary>Gets the warehouse zone the device is assigned to.</summary>
    public Optional<Guid?> WarehouseZoneId { get; }

    /// <summary>Gets the scanner profile of the device.</summary>
    public Optional<Guid?> ProfileId { get; }

    /// <summary>Gets the operator the device is assigned to.</summary>
    public Optional<Guid?> AssignedUserId { get; }
}
