// <copyright file="DecodeScanCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Wms.Scanning.Decoding;

namespace FatturaFacile.Application.Wms.Scanning;

/// <summary>
/// Decodes a scan without any lookup and logs it.
/// </summary>
public sealed record DecodeScanCommand : ICommand<DecodedScan>
{
    /// <summary>Gets the text.</summary>
    public string? Scan { get; init; }

    /// <summary>Gets the device.</summary>
    public string? DeviceUid { get; init; }

    /// <summary>Gets the warehouse.</summary>
    public Guid? WarehouseId { get; init; }
}
