// <copyright file="RmaStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Returns;

/// <summary>
/// The statuses of a return authorisation (RMA) and the moves between them (Laravel "Rma::Statuses" and "Rma::Transitions").
/// </summary>
public static class RmaStatuses
{
    /// <summary>The customer asked for the return.</summary>
    public const string Requested = "requested";

    /// <summary>An approver authorised the return.</summary>
    public const string Approved = "approved";

    /// <summary>The goods arrived.</summary>
    public const string Received = "received";

    /// <summary>The goods were inspected and given a disposition.</summary>
    public const string Inspected = "inspected";

    /// <summary>The return was settled.</summary>
    public const string Resolved = "resolved";

    /// <summary>The return was refused.</summary>
    public const string Rejected = "rejected";

    /// <summary>The case is closed and final.</summary>
    public const string Closed = "closed";

    private static readonly Dictionary<string, IReadOnlyList<string>> Transitions = new(StringComparer.Ordinal)
    {
        [Requested] = [Approved, Rejected],
        [Approved] = [Received, Rejected],
        [Received] = [Inspected],
        [Inspected] = [Resolved, Rejected],
        [Resolved] = [Closed],
        [Rejected] = [Closed],
        [Closed] = [],
    };

    /// <summary>Gets every status.</summary>
    public static IReadOnlyList<string> All { get; } = [Requested, Approved, Received, Inspected, Resolved, Rejected, Closed];

    /// <summary>Gets the statuses of a return still being worked on.</summary>
    public static IReadOnlyList<string> Open { get; } = [Requested, Approved, Received, Inspected];

    /// <summary>Gets the statuses whose goods count against what can still be returned.</summary>
    public static IReadOnlyList<string> Counting { get; } = [Requested, Approved, Received, Inspected, Resolved, Closed];

    /// <summary>
    /// Determines whether a value is a status.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> when the value is a status.</returns>
    public static bool IsValid(string? value) => value is not null && All.Contains(value, StringComparer.Ordinal);

    /// <summary>
    /// Gets the statuses a return can move to.
    /// </summary>
    /// <param name="status">The current status.</param>
    /// <returns>The statuses that may follow.</returns>
    public static IReadOnlyList<string> From(string status) =>
        Transitions.TryGetValue(status, out var next) ? next : [];

    /// <summary>
    /// Determines whether a return can move from a status to another.
    /// </summary>
    /// <param name="from">The current status.</param>
    /// <param name="to">The status asked.</param>
    /// <returns><see langword="true"/> when the move is allowed.</returns>
    public static bool CanMove(string from, string to) => From(from).Contains(to, StringComparer.Ordinal);
}
