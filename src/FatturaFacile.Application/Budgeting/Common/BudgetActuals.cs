// <copyright file="BudgetActuals.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Budgeting.Lines;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Budgeting.Common;

/// <summary>Reads the actuals of the general ledger (posted and reversed entries, so a reversal nets to zero).</summary>
/// <param name="lines">The journal lines.</param>
/// <param name="entries">The journal entries.</param>
/// <param name="accounts">The accounts.</param>
/// <param name="executor">The query executor.</param>
public sealed class BudgetActuals(
    IRepository<JournalLine> lines,
    IRepository<JournalEntry> entries,
    IRepository<LedgerAccount> accounts,
    IQueryExecutor executor)
{
    /// <summary>Sums the actuals per combination and month between two dates.</summary>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The actuals.</returns>
    public async Task<IReadOnlyList<BudgetActualRow>> MonthlyAsync(DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        var query =
            from line in lines.Query()
            join entry in entries.Query() on line.JournalEntryId equals entry.Id
            where (entry.Status == JournalStatuses.Posted || entry.Status == JournalStatuses.Reversed)
                && entry.PostingDate >= @from && entry.PostingDate <= to
            select new
            {
                line.AccountId,
                line.CostCenterId,
                line.ProjectId,
                entry.PostingDate,
                Debit = line.FunctionalDebit ?? line.DebitAmount,
                Credit = line.FunctionalCredit ?? line.CreditAmount,
            };
        var rows = await executor.ToListAsync(query, cancellationToken).ConfigureAwait(false);
        Guid[] ids = [.. rows.Select(r => r.AccountId).Distinct()];
        var creditQuery = accounts.Query().Where(a => ids.Contains(a.Id) && a.NormalBalance == NormalBalances.Credit).Select(a => a.Id);
        var credit = (await executor.ToListAsync(creditQuery, cancellationToken).ConfigureAwait(false)).ToHashSet();

        var sums = new Dictionary<(BudgetLineKey Key, DateOnly Month), decimal>();
        foreach (var row in rows)
        {
            var group = (new BudgetLineKey(row.AccountId, row.CostCenterId, row.ProjectId), new DateOnly(row.PostingDate.Year, row.PostingDate.Month, 1));
            var net = credit.Contains(row.AccountId) ? row.Credit - row.Debit : row.Debit - row.Credit;
            sums[group] = sums.GetValueOrDefault(group) + net;
        }

        return [.. sums.Select(s => new BudgetActualRow(s.Key.Key, s.Key.Month, BudgetNumbers.Round(s.Value, 2)))];
    }
}
