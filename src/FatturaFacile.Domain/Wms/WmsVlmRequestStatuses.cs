// <copyright file="WmsVlmRequestStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// The life cycle of a request to a lift: queued here, dispatched to the gateway, in progress at the bay, then closed (Laravel
/// "VlmRequestStatus").
/// </summary>
public static class WmsVlmRequestStatuses
{
    /// <summary>Stored, not yet sent.</summary>
    public const string Queued = "queued";

    /// <summary>Sent to the gateway.</summary>
    public const string Dispatched = "dispatched";

    /// <summary>The tray is at the bay.</summary>
    public const string InProgress = "in_progress";

    /// <summary>Done (end state).</summary>
    public const string Completed = "completed";

    /// <summary>Refused or failed (end state, can be retried).</summary>
    public const string Failed = "failed";

    /// <summary>Withdrawn (end state).</summary>
    public const string Cancelled = "cancelled";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Queued, Dispatched, InProgress, Completed, Failed, Cancelled];

    /// <summary>Gets the statuses a request can still leave.</summary>
    public static IReadOnlyList<string> Open { get; } = [Queued, Dispatched, InProgress];

    /// <summary>Gets the statuses a gateway can report back (by callback).</summary>
    public static IReadOnlyList<string> Reportable { get; } = [InProgress, Completed, Failed, Cancelled];

    /// <summary>Tells whether a status is an end state.</summary>
    /// <param name="status">The status.</param>
    /// <returns>True for completed, failed and cancelled.</returns>
    public static bool IsTerminal(string status) =>
        string.Equals(status, Completed, StringComparison.Ordinal) || string.Equals(status, Failed, StringComparison.Ordinal) || string.Equals(status, Cancelled, StringComparison.Ordinal);
}
