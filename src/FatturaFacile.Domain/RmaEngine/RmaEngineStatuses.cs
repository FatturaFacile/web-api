// <copyright file="RmaEngineStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.RmaEngine;

/// <summary>
/// The lifecycle of an RMA authorisation of the RMA engine (Laravel enum "RmaStatus"): requested, then approved or rejected,
/// approved goods travel to the dock, are received, inspected and finally settled financially.
/// </summary>
public static class RmaEngineStatuses
{
    /// <summary>The customer asked for the return; customer service has to decide.</summary>
    public const string Requested = "requested";

    /// <summary>The return was approved, the goods are not shipped yet.</summary>
    public const string Approved = "approved";

    /// <summary>The prepaid waybill was booked and the goods are on their way.</summary>
    public const string InTransit = "in_transit";

    /// <summary>The goods arrived at the dock.</summary>
    public const string Received = "received";

    /// <summary>The warehouse inspected the goods.</summary>
    public const string Inspected = "inspected";

    /// <summary>The return was settled financially (final).</summary>
    public const string Settled = "settled";

    /// <summary>The return was refused (final).</summary>
    public const string Rejected = "rejected";

    private static readonly Dictionary<string, IReadOnlyList<string>> Transitions = new(StringComparer.Ordinal)
    {
        [Requested] = [Approved, Rejected],
        [Approved] = [InTransit, Received],
        [InTransit] = [Received],
        [Received] = [Inspected],
        [Inspected] = [Settled],
        [Settled] = [],
        [Rejected] = [],
    };

    private static readonly Dictionary<string, IReadOnlyList<string>> StageMap = new(StringComparer.Ordinal)
    {
        ["pending_approval"] = [Requested],
        ["in_transit"] = [Approved, InTransit],
        ["awaiting_inspection"] = [Received],
        ["ready_for_settlement"] = [Inspected],
    };

    /// <summary>Gets every status.</summary>
    public static IReadOnlyList<string> All { get; } = [Requested, Approved, InTransit, Received, Inspected, Settled, Rejected];

    /// <summary>Gets the stages of the workbench KPI strip and the statuses each one holds.</summary>
    public static IReadOnlyDictionary<string, IReadOnlyList<string>> Stages => StageMap;

    /// <summary>
    /// Tells whether a text is a status.
    /// </summary>
    /// <param name="value">The text.</param>
    /// <returns><see langword="true"/> for a known status.</returns>
    public static bool IsValid(string? value) => value is not null && All.Contains(value, StringComparer.Ordinal);

    /// <summary>
    /// Gets the statuses a return can move to.
    /// </summary>
    /// <param name="status">The current status.</param>
    /// <returns>The allowed targets; none for a final status.</returns>
    public static IReadOnlyList<string> From(string status) =>
        Transitions.TryGetValue(status, out var next) ? next : [];

    /// <summary>
    /// Tells whether a return can move from a status to another.
    /// </summary>
    /// <param name="from">The current status.</param>
    /// <param name="to">The target status.</param>
    /// <returns><see langword="true"/> when the move is allowed.</returns>
    public static bool CanMove(string from, string to) => From(from).Contains(to, StringComparer.Ordinal);
}
