// <copyright file="WmsPickingItemStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// The statuses of the parts of a picking wave: its orders, tasks and lines.
/// </summary>
public static class WmsPickingItemStatuses
{
    /// <summary>Nothing was done yet.</summary>
    public const string Pending = "pending";

    /// <summary>A task or order that is being picked.</summary>
    public const string InProgress = "in_progress";

    /// <summary>A task that is done.</summary>
    public const string Completed = "completed";

    /// <summary>A task of a cancelled wave.</summary>
    public const string Cancelled = "cancelled";

    /// <summary>A line or order that was picked.</summary>
    public const string Picked = "picked";

    /// <summary>A line or order that came up short.</summary>
    public const string ShortPicked = "short_picked";

    /// <summary>A line that was skipped for later.</summary>
    public const string Skipped = "skipped";

    /// <summary>Gets the line statuses that mean goods were touched.</summary>
    public static IReadOnlyList<string> Touched { get; } = [Picked, ShortPicked];
}
