// <copyright file="InventoryBookLedger.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.Book;

/// <summary>
/// The view of the inventory book on the general ledger (the legacy "InventoryLedgerGateway"): the fiscal year of a book, whether a
/// date falls in a closed period, and the balance of the inventory accounts.
/// </summary>
/// <param name="years">The fiscal years.</param>
/// <param name="periods">The fiscal periods.</param>
/// <param name="entries">The journal entries.</param>
/// <param name="lines">The journal lines.</param>
/// <param name="accounts">The ledger accounts.</param>
/// <param name="policies">The counting policies, which name the inventory account.</param>
/// <param name="executor">The query executor.</param>
public sealed class InventoryBookLedger(
    IRepository<FiscalYear> years,
    IRepository<FiscalPeriod> periods,
    IRepository<JournalEntry> entries,
    IRepository<JournalLine> lines,
    IRepository<LedgerAccount> accounts,
    IRepository<InventoryCountPolicy> policies,
    IQueryExecutor executor)
{
    private static readonly string[] ClosedPeriodStatuses = [FiscalPeriodStatuses.Closed, FiscalPeriodStatuses.HardLocked, FiscalPeriodStatuses.LockedByFiduciary];

    /// <summary>
    /// Finds the fiscal year of the tenant with a year number: the year whose code is the number, or that starts in it.
    /// </summary>
    /// <param name="year">The year number.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The fiscal year, or <see langword="null"/> when there is none.</returns>
    public async Task<FiscalYear?> FindYearAsync(int year, CancellationToken cancellationToken)
    {
        var code = year.ToString(CultureInfo.InvariantCulture);
        var all = await years.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        return all.Where(y => string.Equals(y.YearCode, code, StringComparison.Ordinal)).OrderBy(y => y.StartDate).FirstOrDefault()
            ?? all.Where(y => y.StartDate.Year == year).OrderBy(y => y.StartDate).FirstOrDefault();
    }

    /// <summary>
    /// Tells whether a date falls in a closed or locked fiscal year, or in a closed or locked fiscal period.
    /// </summary>
    /// <param name="date">The date.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when the date is in a closed period.</returns>
    public async Task<bool> IsClosedAsync(DateOnly date, CancellationToken cancellationToken)
    {
        var closedYear = await years.AnyAsync(y => y.StartDate <= date && y.EndDate >= date && (y.Status == FiscalYearStatuses.Closed || y.IsLocked), cancellationToken).ConfigureAwait(false);
        return closedYear || await periods.AnyAsync(p => p.StartDate <= date && p.EndDate >= date && ClosedPeriodStatuses.Contains(p.Status), cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Sums the postings of the inventory account of the tenant up to a date (posted and reversed entries, so that a reversal
    /// cancels its entry), in the accounting currency.
    /// </summary>
    /// <param name="asOf">The last day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The debit less the credit.</returns>
    public async Task<decimal> BalanceAsync(DateOnly asOf, CancellationToken cancellationToken)
    {
        var policy = (await policies.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var code = policy?.InventoryAccountCode ?? InventoryCountPolicy.DefaultInventoryAccount;
        var query =
            from line in lines.Query()
            join entry in entries.Query() on line.JournalEntryId equals entry.Id
            join account in accounts.Query() on line.AccountId equals account.Id
            where account.AccountCode == code
                && (entry.Status == JournalStatuses.Posted || entry.Status == JournalStatuses.Reversed)
                && entry.PostingDate <= asOf
            select new Posting(line.FunctionalDebit, line.DebitAmount, line.FunctionalCredit, line.CreditAmount);
        var postings = await executor.ToListAsync(query, cancellationToken).ConfigureAwait(false);
        return postings.Sum(p => (p.FunctionalDebit ?? p.Debit) - (p.FunctionalCredit ?? p.Credit));
    }

    private sealed record Posting(decimal? FunctionalDebit, decimal Debit, decimal? FunctionalCredit, decimal Credit);
}
