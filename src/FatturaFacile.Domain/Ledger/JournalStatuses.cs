// <copyright file="JournalStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// The statuses of a journal (Laravel "journal_entries.status").
/// </summary>
public static class JournalStatuses
{
    /// <summary>
    /// The maximum length of a status.
    /// </summary>
    public const int MaxLength = 30;

    /// <summary>
    /// The journal is saved and not posted.
    /// </summary>
    public const string Draft = "draft";

    /// <summary>
    /// The journal waits for the approval of a second person (four-eyes principle).
    /// </summary>
    public const string PendingApproval = "pending_approval";

    /// <summary>
    /// The journal is posted to the ledger.
    /// </summary>
    public const string Posted = "posted";

    /// <summary>
    /// The journal was posted and then reversed by a storno entry.
    /// </summary>
    public const string Reversed = "reversed";

    /// <summary>
    /// The journal was rejected at the approval and is kept for the audit trail.
    /// </summary>
    public const string Rejected = "rejected";

    /// <summary>
    /// Gets every status.
    /// </summary>
    public static IReadOnlyList<string> All { get; } = [Draft, PendingApproval, Posted, Reversed, Rejected];

    /// <summary>
    /// Tells whether a text is a journal status.
    /// </summary>
    /// <param name="value">The text.</param>
    /// <returns><see langword="true"/> for a status.</returns>
    public static bool IsValid(string? value) => value is not null && All.Contains(value, StringComparer.Ordinal);

    /// <summary>
    /// Tells whether the status counts in the balances: posted and reversed entries (a reversal cancels its original).
    /// </summary>
    /// <param name="value">The status.</param>
    /// <returns><see langword="true"/> for a posted or reversed entry.</returns>
    public static bool IsLedgerStatus(string? value) =>
        string.Equals(value, Posted, StringComparison.Ordinal) || string.Equals(value, Reversed, StringComparison.Ordinal);
}
