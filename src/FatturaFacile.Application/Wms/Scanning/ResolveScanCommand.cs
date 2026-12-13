// <copyright file="ResolveScanCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.Scanning;

/// <summary>
/// Decodes a scan, resolves it to its records and logs it.
/// </summary>
public sealed record ResolveScanCommand : ICommand<ResolvedScanDto>
{
    /// <summary>Gets the text.</summary>
    public string? Scan { get; init; }

    /// <summary>Gets the device.</summary>
    public string? DeviceUid { get; init; }

    /// <summary>Gets the warehouse.</summary>
    public Guid? WarehouseId { get; init; }
}
