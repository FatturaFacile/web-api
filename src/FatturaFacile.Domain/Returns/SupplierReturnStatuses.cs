// <copyright file="SupplierReturnStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Returns;

/// <summary>
/// The statuses of a return to the supplier and the moves between them (Laravel "SupplierReturn::Statuses" and
/// "SupplierReturn::Transitions"): draft to shipped to credited to closed, shipped to closed and draft to cancelled.
/// </summary>
public static class SupplierReturnStatuses
{
    /// <summary>The return is being prepared; the goods are still in the warehouse.</summary>
    public const string Draft = "draft";

    /// <summary>The goods left the warehouse.</summary>
    public const string Shipped = "shipped";

    /// <summary>The supplier granted its credit.</summary>
    public const string Credited = "credited";

    /// <summary>The case is closed and final.</summary>
    public const string Closed = "closed";

    /// <summary>The return was cancelled before it shipped.</summary>
    public const string Cancelled = "cancelled";

    private static readonly Dictionary<string, IReadOnlyList<string>> Transitions = new(StringComparer.Ordinal)
    {
        [Draft] = [Shipped, Cancelled],
        [Shipped] = [Credited, Closed],
        [Credited] = [Closed],
        [Closed] = [],
        [Cancelled] = [],
    };

    /// <summary>Gets every status.</summary>
    public static IReadOnlyList<string> All { get; } = [Draft, Shipped, Credited, Closed, Cancelled];

    /// <summary>Gets the statuses of a return still waiting for its credit or its shipment.</summary>
    public static IReadOnlyList<string> Open { get; } = [Draft, Shipped, Credited];

    /// <summary>Gets the statuses whose credit is still expected from the supplier.</summary>
    public static IReadOnlyList<string> Expecting { get; } = [Draft, Shipped];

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
