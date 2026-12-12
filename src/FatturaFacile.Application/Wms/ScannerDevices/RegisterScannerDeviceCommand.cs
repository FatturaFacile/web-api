// <copyright file="RegisterScannerDeviceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.ScannerDevices;

/// <summary>
/// Registers a terminal by its unique device id, or refreshes the record of one already known ("POST /api/v1/wms/devices/register").
/// </summary>
public sealed record RegisterScannerDeviceCommand : ICommand<ScannerDeviceDto>, ITransactionalRequest, IScannerDeviceBody
{
    /// <summary>Gets the unique id of the terminal.</summary>
    public Optional<string?> DeviceUid { get; init; }

    /// <summary>Gets the IP address the request came from.</summary>
    public string? ClientIp { get; init; }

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
