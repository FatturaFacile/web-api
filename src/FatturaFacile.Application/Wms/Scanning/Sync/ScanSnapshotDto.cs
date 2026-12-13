// <copyright file="ScanSnapshotDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Scanning.Sync;

/// <summary>
/// What a terminal needs to work offline.
/// </summary>
public sealed record ScanSnapshotDto
{
    /// <summary>Gets the server time.</summary>
    public DateTime ServerTime { get; init; }

    /// <summary>Gets the value to send as "since" of the next pull.</summary>
    public DateTime Cursor { get; init; }

    /// <summary>Gets a value indicating whether everything was asked.</summary>
    public bool Full { get; init; }

    /// <summary>Gets a value indicating whether more items follow.</summary>
    public bool HasMore { get; init; }

    /// <summary>Gets the offset of the next items.</summary>
    public int? NextOffset { get; init; }

    /// <summary>Gets the items.</summary>
    public IReadOnlyList<ScanSnapshotItemDto> Items { get; init; } = [];

    /// <summary>Gets the bins.</summary>
    public IReadOnlyList<ScannedBinInfo> Bins { get; init; } = [];

    /// <summary>Gets the decoding rules.</summary>
    public IReadOnlyDictionary<string, object?> Gs1Rules { get; init; } = new Dictionary<string, object?>(StringComparer.Ordinal);

    /// <summary>Gets the sync settings.</summary>
    public IReadOnlyDictionary<string, object?> Sync { get; init; } = new Dictionary<string, object?>(StringComparer.Ordinal);

    /// <summary>Gets the open work.</summary>
    public IReadOnlyDictionary<string, object?> Tasks { get; init; } = new Dictionary<string, object?>(StringComparer.Ordinal);

    /// <summary>Gets the device and its profile.</summary>
    public IReadOnlyDictionary<string, object?>? Device { get; init; }
}
