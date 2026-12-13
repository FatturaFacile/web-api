// <copyright file="PullScanSnapshotQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.Scanning.Sync;

/// <summary>
/// Reads the offline snapshot, whole or the changes since a moment.
/// </summary>
public sealed record PullScanSnapshotQuery : IQuery<ScanSnapshotDto>
{
    /// <summary>Gets the moment of the last pull.</summary>
    public DateTime? Since { get; init; }

    /// <summary>Gets the warehouse.</summary>
    public Guid? WarehouseId { get; init; }

    /// <summary>Gets the number of items.</summary>
    public int? Limit { get; init; }

    /// <summary>Gets the items to skip.</summary>
    public int? Offset { get; init; }

    /// <summary>Gets the device.</summary>
    public string? DeviceUid { get; init; }
}
