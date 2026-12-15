// <copyright file="WmsPickingWaveStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// The statuses of a picking wave (Laravel "WaveStatus").
/// </summary>
public static class WmsPickingWaveStatuses
{
    /// <summary>Planned, not yet offered to the operators.</summary>
    public const string Draft = "draft";

    /// <summary>Offered to the operators.</summary>
    public const string Released = "released";

    /// <summary>Picking has started.</summary>
    public const string InProgress = "in_progress";

    /// <summary>Some tasks are done.</summary>
    public const string PartiallyPicked = "partially_picked";

    /// <summary>Every line is closed.</summary>
    public const string Picked = "picked";

    /// <summary>At the packing station.</summary>
    public const string Packing = "packing";

    /// <summary>Finished.</summary>
    public const string Completed = "completed";

    /// <summary>Cancelled.</summary>
    public const string Cancelled = "cancelled";

    /// <summary>Gets every status.</summary>
    public static IReadOnlyList<string> All { get; } = [Draft, Released, InProgress, PartiallyPicked, Picked, Packing, Completed, Cancelled];

    /// <summary>Gets the statuses of a wave that still owns its sales orders.</summary>
    public static IReadOnlyList<string> Active { get; } = [Draft, Released, InProgress, PartiallyPicked, Picked, Packing];

    /// <summary>Gets the statuses in which a wave can still be changed.</summary>
    public static IReadOnlyList<string> Open { get; } = [Draft, Released, InProgress, PartiallyPicked];
}
