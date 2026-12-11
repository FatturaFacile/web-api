// <copyright file="ChainStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.DownPayments;

/// <summary>
/// The lifecycle of a down-payment chain.
/// </summary>
public static class ChainStatuses
{
    /// <summary>Opened, nothing issued.</summary>
    public const string Draft = "draft";

    /// <summary>Documents or installments exist.</summary>
    public const string Active = "active";

    /// <summary>An advance was deducted.</summary>
    public const string PartiallySettled = "partially_settled";

    /// <summary>Closed by the final invoice.</summary>
    public const string Settled = "settled";

    /// <summary>Cancelled before issuing anything.</summary>
    public const string Cancelled = "cancelled";

    /// <summary>Earnest money was forfeited on breach.</summary>
    public const string Forfeited = "forfeited";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Draft, Active, PartiallySettled, Settled, Cancelled, Forfeited];

    /// <summary>Tells whether a chain in this status accepts no further invoices.</summary>
    /// <param name="status">The status.</param>
    /// <returns>True when settled, cancelled or forfeited.</returns>
    public static bool IsClosed(string? status) =>
        string.Equals(status, Settled, StringComparison.Ordinal)
        || string.Equals(status, Cancelled, StringComparison.Ordinal)
        || string.Equals(status, Forfeited, StringComparison.Ordinal);
}
