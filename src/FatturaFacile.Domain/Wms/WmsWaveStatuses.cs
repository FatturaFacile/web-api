// <copyright file="WmsWaveStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// The statuses of a WMS task wave (Laravel "WmsWave::Statuses").
/// </summary>
public static class WmsWaveStatuses
{
    /// <summary>The wave is planned and not released to the floor yet.</summary>
    public const string Planned = "planned";

    /// <summary>The wave is released: its tasks are being worked.</summary>
    public const string Released = "released";

    /// <summary>Every task of the wave is closed.</summary>
    public const string Completed = "completed";

    /// <summary>The wave was cancelled before any work started.</summary>
    public const string Cancelled = "cancelled";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Planned, Released, Completed, Cancelled];

    /// <summary>Gets the statuses of a wave that is still open.</summary>
    public static IReadOnlyList<string> Open { get; } = [Planned, Released];
}
