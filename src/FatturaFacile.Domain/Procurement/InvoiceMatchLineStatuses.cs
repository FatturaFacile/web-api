// <copyright file="InvoiceMatchLineStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Procurement;

/// <summary>
/// The outcome of one line of a matching run (Laravel "InvoiceMatchLineStatus").
/// </summary>
public static class InvoiceMatchLineStatuses
{
    /// <summary>
    /// The line agrees with the order.
    /// </summary>
    public const string Matched = "matched";

    /// <summary>
    /// The line differs inside the tolerance.
    /// </summary>
    public const string WithinTolerance = "within_tolerance";

    /// <summary>
    /// The unit price is above the tolerance.
    /// </summary>
    public const string PriceVariance = "price_variance";

    /// <summary>
    /// The quantity is above the tolerance.
    /// </summary>
    public const string QuantityVariance = "quantity_variance";

    /// <summary>
    /// The goods were not received.
    /// </summary>
    public const string NotReceived = "not_received";

    /// <summary>
    /// No order line fits the invoice line.
    /// </summary>
    public const string Unmatched = "unmatched";

    /// <summary>
    /// A person accepted the discrepancy.
    /// </summary>
    public const string Accepted = "accepted";

    /// <summary>
    /// Gets the statuses that count as a discrepancy.
    /// </summary>
    public static IReadOnlyList<string> Blocking { get; } = [PriceVariance, QuantityVariance, NotReceived, Unmatched];

    /// <summary>
    /// Determines whether a status is a discrepancy.
    /// </summary>
    /// <param name="status">The status.</param>
    /// <returns><see langword="true"/> for a discrepancy.</returns>
    public static bool IsBlocking(string? status) => status is not null && Blocking.Contains(status, StringComparer.Ordinal);
}
