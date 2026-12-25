// <copyright file="StatutoryLedgerReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>Reads the statutory book of the general ledger. The sums are made in memory, as not every provider sums decimals.</summary>
/// <param name="lines">The journal lines.</param>
/// <param name="entries">The journal entries.</param>
/// <param name="accounts">The accounts.</param>
/// <param name="executor">The query executor.</param>
public sealed class StatutoryLedgerReader(
    IRepository<JournalLine> lines,
    IRepository<JournalEntry> entries,
    IRepository<LedgerAccount> accounts,
    IQueryExecutor executor)
{
    /// <summary>Reads the income statement movements of a period, without closing journals.</summary>
    /// <param name="first">The first day.</param>
    /// <param name="last">The last day.</param>
    /// <param name="companyId">The company of the fiscal year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The accounts.</returns>
    public async Task<IReadOnlyList<StatutoryAccountBalance>> MovementsAsync(DateOnly first, DateOnly last, Guid? companyId, CancellationToken cancellationToken)
    {
        var postings = await PostingsAsync(first, last, companyId, cancellationToken).ConfigureAwait(false);
        return Sum(postings.Where(p => !p.IsClosing && LedgerBalanceTypes.IsIncome(p.Type)));
    }

    /// <summary>
    /// Reads the balance sheet balances at a date. Closing journals of the year that starts at <paramref name="yearStart"/> are left
    /// out, the earlier ones are kept.
    /// </summary>
    /// <param name="yearStart">The first day of the year.</param>
    /// <param name="last">The last day.</param>
    /// <param name="companyId">The company of the fiscal year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The accounts.</returns>
    public async Task<IReadOnlyList<StatutoryAccountBalance>> CumulativeAsync(DateOnly yearStart, DateOnly last, Guid? companyId, CancellationToken cancellationToken)
    {
        var postings = await PostingsAsync(first: null, last, companyId, cancellationToken).ConfigureAwait(false);
        return Sum(postings.Where(p => LedgerBalanceTypes.IsBalanceSheet(p.Type) && (!p.IsClosing || p.PostingDate < yearStart)));
    }

    /// <summary>Reads the lines of a period without closing journals, for the direct cash flow.</summary>
    /// <param name="first">The first day.</param>
    /// <param name="last">The last day.</param>
    /// <param name="companyId">The company of the fiscal year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lines.</returns>
    public async Task<IReadOnlyList<StatutoryPosting>> LinesAsync(DateOnly first, DateOnly last, Guid? companyId, CancellationToken cancellationToken)
    {
        var postings = await PostingsAsync(first, last, companyId, cancellationToken).ConfigureAwait(false);
        return [.. postings.Where(p => !p.IsClosing)];
    }

    private static List<StatutoryAccountBalance> Sum(IEnumerable<StatutoryPosting> postings) =>
    [
        .. postings
            .GroupBy(p => p.AccountId)
            .Select(g => (First: g.First(), Debit: g.Sum(p => p.FunctionalDebit ?? p.Debit), Credit: g.Sum(p => p.FunctionalCredit ?? p.Credit)))
            .Select(g => new StatutoryAccountBalance(
                g.First.AccountId, g.First.Code, g.First.Name, g.First.Type, g.First.ReconciliationType, g.First.ReportingClass, g.First.StatutoryCode, g.Debit, g.Credit))
            .OrderBy(b => b.Code, StringComparer.Ordinal),
    ];

    private Task<IReadOnlyList<StatutoryPosting>> PostingsAsync(DateOnly? first, DateOnly last, Guid? companyId, CancellationToken cancellationToken)
    {
        var posted = entries.Query()
            .Where(e => (e.Status == JournalStatuses.Posted || e.Status == JournalStatuses.Reversed) && e.LedgerType == JournalTypes.StatutoryLedger)
            .Where(e => e.JournalType != JournalTypes.Opening && e.SourceDocumentType != JournalTypes.OpeningBalanceSource)
            .Where(e => e.PostingDate <= last)
            .Where(e => companyId == null || e.CompanyId == null || e.CompanyId == companyId);
        if (first is { } start)
        {
            posted = posted.Where(e => e.PostingDate >= start);
        }

        var query =
            from line in lines.Query()
            join entry in posted on line.JournalEntryId equals entry.Id
            join account in accounts.Query() on line.AccountId equals account.Id
            select new StatutoryPosting(
                entry.Id,
                entry.PostingDate,
                entry.JournalType == JournalTypes.Closing || entry.SourceDocumentType == JournalTypes.YearEndClosingSource,
                account.Id,
                account.AccountCode,
                account.Name,
                account.AccountType,
                account.ReconciliationType,
                account.ReportingClass,
                account.StatutoryCode,
                line.FunctionalDebit,
                line.DebitAmount,
                line.FunctionalCredit,
                line.CreditAmount);
        return executor.ToListAsync(query, cancellationToken);
    }
}
