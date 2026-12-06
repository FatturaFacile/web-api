// <copyright file="InvoiceMatchStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Procurement;

/// <summary>
/// The outcome of a matching run of a supplier invoice (Laravel "InvoiceMatchStatus"): the blocking ones hold the payment.
/// </summary>
public static class InvoiceMatchStatuses
{
    /// <summary>
    /// The invoice agrees with the order and the goods received.
    /// </summary>
    public const string Matched = "matched";

    /// <summary>
    /// The invoice differs from the order inside the tolerance.
    /// </summary>
    public const string WithinTolerance = "within_tolerance";

    /// <summary>
    /// The invoice differs beyond the tolerance: the payment is blocked.
    /// </summary>
    public const string BlockedDiscrepancy = "blocked_discrepancy";

    /// <summary>
    /// A credit note was requested from the supplier: the payment stays blocked.
    /// </summary>
    public const string PendingCreditNote = "pending_credit_note";

    /// <summary>
    /// A supervisor accepted the discrepancies.
    /// </summary>
    public const string OverrideApproved = "override_approved";

    /// <summary>
    /// The discrepant lines were accepted one by one.
    /// </summary>
    public const string Resolved = "resolved";

    /// <summary>
    /// Gets every status, in the order of the dashboard.
    /// </summary>
    public static IReadOnlyList<string> All { get; } = [Matched, WithinTolerance, BlockedDiscrepancy, PendingCreditNote, OverrideApproved, Resolved];

    /// <summary>
    /// Gets the statuses that block the payment.
    /// </summary>
    public static IReadOnlyList<string> Blocking { get; } = [BlockedDiscrepancy, PendingCreditNote];

    /// <summary>
    /// Gets the statuses that leave the invoice payable.
    /// </summary>
    public static IReadOnlyList<string> Clearing { get; } = [Matched, WithinTolerance, OverrideApproved, Resolved];

    /// <summary>
    /// Determines whether a status blocks the payment.
    /// </summary>
    /// <param name="status">The status.</param>
    /// <returns><see langword="true"/> when the payment is blocked.</returns>
    public static bool IsBlocking(string? status) => status is not null && Blocking.Contains(status, StringComparer.Ordinal);
}
