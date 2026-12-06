// <copyright file="IYearEndJournalGateway.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Accounting;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Closing;

/// <summary>
/// The journal side of the year-end closing (Laravel "DoubleEntryPostingService", "LedgerBalanceReader" and
/// "PeriodClosingLedgerBooks"): the result of a year in a book, the closing entry, the opening entry of the next year and their
/// reversal; implemented by <see cref="Journals.JournalYearEndGateway"/> over the journal tables. Every method is idempotent: a closing or an
/// opening already posted for the year and the book is returned instead of being posted twice.
/// </summary>
public interface IYearEndJournalGateway
{
    /// <summary>
    /// Computes the result of the revenue and expense accounts of a year in a book. Nothing is posted.
    /// </summary>
    /// <param name="year">The fiscal year.</param>
    /// <param name="book">The ledger book.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result: positive for a profit, negative for a loss.</returns>
    public Task<decimal> NetResultAsync(FiscalYear year, LedgerBook book, CancellationToken cancellationToken);

    /// <summary>
    /// Finds the closing entry already posted for a year and a book.
    /// </summary>
    /// <param name="year">The fiscal year.</param>
    /// <param name="book">The ledger book.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The closing entry, or <see langword="null"/> when none was posted.</returns>
    public Task<YearEndJournal?> FindClosingAsync(FiscalYear year, LedgerBook book, CancellationToken cancellationToken);

    /// <summary>
    /// Posts the closing entry of a year in a book.
    /// </summary>
    /// <param name="request">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The entry and the result of the year; no entry when the year had nothing to close.</returns>
    public Task<YearEndClosingResult> CloseAsync(YearEndClosingRequest request, CancellationToken cancellationToken);

    /// <summary>
    /// Posts the opening entry of the next year in a book, or returns the one already posted.
    /// </summary>
    /// <param name="request">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The entry, or <see langword="null"/> when there is no next year or no balance to carry forward.</returns>
    public Task<YearEndJournal?> OpenAsync(YearEndOpeningRequest request, CancellationToken cancellationToken);

    /// <summary>
    /// Reverses the closing entry and the opening entries of a reopened year (and unlocks the periods they were posted in).
    /// </summary>
    /// <param name="request">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the entries are reversed.</returns>
    public Task ReverseAsync(YearEndReversalRequest request, CancellationToken cancellationToken);
}
