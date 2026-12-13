// <copyright file="WmsScanSyncStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// The states of an offline scan event.
/// </summary>
public static class WmsScanSyncStatuses
{
    /// <summary>The event was applied.</summary>
    public const string Processed = "processed";

    /// <summary>The event was refused and waits for a supervisor.</summary>
    public const string Conflict = "conflict";

    /// <summary>A refused event was applied later.</summary>
    public const string Resolved = "resolved";

    /// <summary>A refused event was dropped.</summary>
    public const string Discarded = "discarded";

    /// <summary>Gets every state.</summary>
    public static IReadOnlyList<string> All { get; } = [Processed, Conflict, Resolved, Discarded];
}
