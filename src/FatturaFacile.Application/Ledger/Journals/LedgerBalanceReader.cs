// <copyright file="LedgerBalanceReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Ledger.Journals;

/// <summary>
/// Reads the balances of a book from the posted journals (Laravel "LedgerBalanceReader"). A reversed entry stays in the sums together with
/// its reversal, so the two cancel out. Every amount is in the accounting currency of the tenant. The sums are made in memory: the
/// decimal columns cannot be summed by every database provider.
/// </summary>
/// <param name="lines">The journal line repository.</param>
/// <param name="entries">The journal repository.</param>
/// <param name="accounts">The account repository.</param>
/// <param name="executor">The query executor.</param>
public sealed class LedgerBalanceReader(
    IRepository<JournalLine> lines,
    IRepository<JournalEntry> entries,
    IRepository<LedgerAccount> accounts,
    IQueryExecutor executor)
{
    /// <summary>
    /// Gets the account types of the income statement.
    /// </summary>
    public static IReadOnlyList<string> IncomeTypes { get; } = [LedgerAccountTypes.Revenue, LedgerAccountTypes.Cogs, LedgerAccountTypes.Expense];

    /// <summary>
    /// Gets the account types of the balance sheet. Memo and statistical accounts belong to no statement.
    /// </summary>
    public static IReadOnlyList<string> BalanceSheetTypes { get; } = [LedgerAccountTypes.Asset, LedgerAccountTypes.Liability, LedgerAccountTypes.Equity, LedgerAccountTypes.Wip];

    /// <summary>
    /// Reads the income statement accounts for the postings between two dates, without opening and closing entries.
    /// </summary>
    /// <param name="firstDay">The first day.</param>
    /// <param name="lastDay">The last day.</param>
    /// <param name="ledgerType">The book.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The accounts with their debit and credit, by account code.</returns>
    public Task<IReadOnlyList<AccountBalanceRow>> IncomeMovementsAsync(DateOnly firstDay, DateOnly lastDay, string ledgerType, CancellationToken cancellationToken)
    {
        var types = IncomeTypes.ToList();
        var posted = PostedEntries(ledgerType)
            .Where(e => e.PostingDate >= firstDay && e.PostingDate <= lastDay)
            .Where(e => e.JournalType != JournalTypes.Closing && e.SourceDocumentType != JournalTypes.YearEndClosingSource);
        return SumAsync(Postings(posted, types), cancellationToken);
    }

    /// <summary>
    /// Reads the balance sheet accounts at a date, built from every posting up to it (closing entries included, opening entries left
    /// out because they repeat balances that are in the ledger already), for the opening balances of the next year.
    /// </summary>
    /// <param name="lastDay">The last day.</param>
    /// <param name="ledgerType">The book.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The accounts with their debit and credit, by account code.</returns>
    public Task<IReadOnlyList<AccountBalanceRow>> ClosedBalancesAsync(DateOnly lastDay, string ledgerType, CancellationToken cancellationToken)
    {
        var types = BalanceSheetTypes.ToList();
        var posted = PostedEntries(ledgerType).Where(e => e.PostingDate <= lastDay);
        return SumAsync(Postings(posted, types), cancellationToken);
    }

    private IQueryable<JournalEntry> PostedEntries(string ledgerType) =>
        entries.Query()
            .Where(e => (e.Status == JournalStatuses.Posted || e.Status == JournalStatuses.Reversed) && e.LedgerType == ledgerType)
            .Where(e => e.JournalType != JournalTypes.Opening && e.SourceDocumentType != JournalTypes.OpeningBalanceSource);

    private IQueryable<Posting> Postings(IQueryable<JournalEntry> posted, List<string> types) =>
        from line in lines.Query()
        join entry in posted on line.JournalEntryId equals entry.Id
        join account in accounts.Query() on line.AccountId equals account.Id
        where types.Contains(account.AccountType)
        select new Posting(account.Id, account.AccountCode, account.AccountType, line.FunctionalDebit, line.DebitAmount, line.FunctionalCredit, line.CreditAmount);

    private async Task<IReadOnlyList<AccountBalanceRow>> SumAsync(IQueryable<Posting> query, CancellationToken cancellationToken)
    {
        var postings = await executor.ToListAsync(query, cancellationToken).ConfigureAwait(false);
        return
        [
            .. postings
                .GroupBy(p => (p.AccountId, p.Code, p.Type))
                .Select(g => new AccountBalanceRow(g.Key.AccountId, g.Key.Code, g.Key.Type, g.Sum(p => p.FunctionalDebit ?? p.Debit), g.Sum(p => p.FunctionalCredit ?? p.Credit)))
                .OrderBy(r => r.AccountCode, StringComparer.Ordinal),
        ];
    }

    private sealed record Posting(Guid AccountId, string Code, string Type, decimal? FunctionalDebit, decimal Debit, decimal? FunctionalCredit, decimal Credit);
}
