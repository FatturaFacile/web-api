// <copyright file="WmsTaskStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// The statuses of a WMS task (Laravel "WmsTask::Statuses").
/// </summary>
public static class WmsTaskStatuses
{
    /// <summary>The task waits for an operator.</summary>
    public const string Open = "open";

    /// <summary>The task is assigned to an operator.</summary>
    public const string Assigned = "assigned";

    /// <summary>The operator is working on the task.</summary>
    public const string InProgress = "in_progress";

    /// <summary>The task is done.</summary>
    public const string Completed = "completed";

    /// <summary>The task is done with less than the planned quantity.</summary>
    public const string ShortCompleted = "short_completed";

    /// <summary>The operator skipped the task.</summary>
    public const string Skipped = "skipped";

    /// <summary>The task was cancelled.</summary>
    public const string Cancelled = "cancelled";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Open, Assigned, InProgress, Completed, ShortCompleted, Skipped, Cancelled];

    /// <summary>Gets the statuses of a task that is still to be done.</summary>
    public static IReadOnlyList<string> Active { get; } = [Open, Assigned, InProgress];

    /// <summary>Gets the statuses of a task that needs no more work.</summary>
    public static IReadOnlyList<string> Closed { get; } = [Completed, ShortCompleted, Skipped, Cancelled];

    /// <summary>Gets the statuses of a task whose work has started or is done.</summary>
    public static IReadOnlyList<string> Started { get; } = [InProgress, Completed, ShortCompleted];
}
