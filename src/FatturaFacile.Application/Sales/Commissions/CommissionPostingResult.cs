// <copyright file="CommissionPostingResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Commissions;

/// <summary>
/// The answer of the ledger to a commission accrual: the journal entry that was booked or the reason it was refused.
/// </summary>
/// <param name="JournalEntryId">The journal entry the ledger booked, or <see langword="null"/> when it booked none.</param>
/// <param name="RefusalReason">The reason the ledger refused the entry, or <see langword="null"/> when it accepted it.</param>
public sealed record CommissionPostingResult(Guid? JournalEntryId, string? RefusalReason)
{
    /// <summary>
    /// Gets a value indicating whether the ledger refused the entry.
    /// </summary>
    public bool IsRefused => RefusalReason is not null;

    /// <summary>
    /// Builds the answer of a ledger that accepted the entry.
    /// </summary>
    /// <param name="journalEntryId">The journal entry that was booked, or <see langword="null"/> when none was.</param>
    /// <returns>The result.</returns>
    public static CommissionPostingResult Booked(Guid? journalEntryId) => new(journalEntryId, RefusalReason: null);

    /// <summary>
    /// Builds the answer of a ledger that refused the entry.
    /// </summary>
    /// <param name="reason">The reason of the refusal.</param>
    /// <returns>The result.</returns>
    public static CommissionPostingResult Refuse(string reason)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(reason);
        return new CommissionPostingResult(JournalEntryId: null, reason);
    }
}
