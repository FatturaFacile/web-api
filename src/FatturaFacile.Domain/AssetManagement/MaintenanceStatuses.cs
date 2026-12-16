// <copyright file="MaintenanceStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.AssetManagement;

/// <summary>The statuses of a maintenance work order.</summary>
public static class MaintenanceStatuses
{
    /// <summary>Planned, not started.</summary>
    public const string Scheduled = "scheduled";

    /// <summary>Waiting for an approval.</summary>
    public const string PendingApproval = "pending_approval";

    /// <summary>Being executed.</summary>
    public const string InProgress = "in_progress";

    /// <summary>Done.</summary>
    public const string Completed = "completed";

    /// <summary>Cancelled.</summary>
    public const string Cancelled = "cancelled";

    /// <summary>Gets the statuses of a work order that is still open.</summary>
    public static IReadOnlyList<string> Open { get; } = [Scheduled, PendingApproval, InProgress];

    /// <summary>Tells whether a work order is completed or cancelled.</summary>
    /// <param name="status">The status.</param>
    /// <returns><see langword="true"/> when nothing more happens to it.</returns>
    public static bool IsClosed(string status) =>
        string.Equals(status, Completed, StringComparison.Ordinal) || string.Equals(status, Cancelled, StringComparison.Ordinal);

    /// <summary>Tells whether spare parts can be issued to a work order.</summary>
    /// <param name="status">The status.</param>
    /// <returns><see langword="true"/> when it is scheduled or in progress.</returns>
    public static bool TakesParts(string status) =>
        string.Equals(status, Scheduled, StringComparison.Ordinal) || string.Equals(status, InProgress, StringComparison.Ordinal);
}
