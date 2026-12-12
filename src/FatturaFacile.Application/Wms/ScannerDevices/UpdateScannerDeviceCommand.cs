// <copyright file="UpdateScannerDeviceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.ScannerDevices;

/// <summary>
/// Changes a scanning device ("PUT /api/v1/wms/devices/{id}"): only the fields that are sent change.
/// </summary>
/// <param name="ScannerDeviceId">The device.</param>
public sealed record UpdateScannerDeviceCommand(Guid ScannerDeviceId) : ICommand<ScannerDeviceDto>, ITransactionalRequest, IScannerDeviceBody
{
    /// <summary>Gets the status.</summary>
    public Optional<string?> Status { get; init; }

    /// <inheritdoc />
    public Optional<string?> Name { get; init; }

    /// <inheritdoc />
    public Optional<string?> VendorDriver { get; init; }

    /// <inheritdoc />
    public Optional<string?> Model { get; init; }

    /// <inheritdoc />
    public Optional<string?> OsVersion { get; init; }

    /// <inheritdoc />
    public Optional<string?> AppVersion { get; init; }

    /// <inheritdoc />
    public Optional<Guid?> WarehouseId { get; init; }

    /// <inheritdoc />
    public Optional<Guid?> WarehouseZoneId { get; init; }

    /// <inheritdoc />
    public Optional<Guid?> ProfileId { get; init; }

    /// <inheritdoc />
    public Optional<Guid?> AssignedUserId { get; init; }
}
