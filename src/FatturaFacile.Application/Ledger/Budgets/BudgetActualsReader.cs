// <copyright file="BudgetActualsReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Ledger.Budgets;

/// <summary>
/// Reads what was actually posted in a fiscal year, by account, cost center and period, to compare it with a budget. Only the
/// statutory book is read; posted and reversed journals count (a reversal cancels its original), the opening and closing journals do not.
/// The sums are made in memory: the decimal columns cannot be summed by every database provider.
/// </summary>
/// <param name="lines">The journal line repository.</param>
/// <param name="entries">The journal repository.</param>
/// <param name="periods">The fiscal period repository.</param>
/// <param name="executor">The query executor.</param>
public sealed class BudgetActualsReader(
    IRepository<JournalLine> lines,
    IRepository<JournalEntry> entries,
    IRepository<FiscalPeriod> periods,
    IQueryExecutor executor)
{
    /// <summary>
    /// Reads the postings of a fiscal year.
    /// </summary>
    /// <param name="fiscalYearId">The fiscal year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The postings by account, cost center and period.</returns>
    public async Task<IReadOnlyList<BudgetActual>> ReadAsync(Guid fiscalYearId, CancellationToken cancellationToken)
    {
        var posted = entries.Query()
            .Where(e => (e.Status == JournalStatuses.Posted || e.Status == JournalStatuses.Reversed) && e.LedgerType == JournalTypes.StatutoryLedger)
            .Where(e => e.JournalType != JournalTypes.Opening && e.JournalType != JournalTypes.Closing)
            .Where(e => e.SourceDocumentType != JournalTypes.YearEndClosingSource && e.SourceDocumentType != JournalTypes.OpeningBalanceSource);
        var query =
            from line in lines.Query()
            join entry in posted on line.JournalEntryId equals entry.Id
            join period in periods.Query() on entry.FiscalPeriodId equals period.Id
            where period.FiscalYearId == fiscalYearId
            select new Posting(line.AccountId, line.CostCenterId, period.PeriodNumber, line.FunctionalDebit, line.DebitAmount, line.FunctionalCredit, line.CreditAmount);
        var postings = await executor.ToListAsync(query, cancellationToken).ConfigureAwait(false);
        return
        [
            .. postings
                .GroupBy(p => (p.AccountId, p.CostCenterId, Period: Math.Min(p.PeriodNumber, LedgerBudgetLine.LastPeriod)))
                .Select(g => new BudgetActual(g.Key.AccountId, g.Key.CostCenterId, g.Key.Period, g.Sum(p => p.FunctionalDebit ?? p.Debit), g.Sum(p => p.FunctionalCredit ?? p.Credit))),
        ];
    }

    private sealed record Posting(Guid AccountId, Guid? CostCenterId, int PeriodNumber, decimal? FunctionalDebit, decimal Debit, decimal? FunctionalCredit, decimal Credit);
}
