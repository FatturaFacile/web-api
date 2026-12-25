// <copyright file="ConsolidationCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.CorporateGroup;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.CorporateGroup;

/// <summary>
/// The arithmetic of a line-by-line consolidation: the movements of the companies are added by account code at the share of the
/// group, then the intragroup balances are removed. Minority interests and unrealised margins are not computed.
/// </summary>
public static class ConsolidationCalculator
{
    private const decimal BalanceTolerance = 0.01m;

    /// <summary>Builds the accounts and the totals of a run; the run and the rows get their identifiers here.</summary>
    /// <param name="run">The run, whose totals are set.</param>
    /// <param name="shares">The share of each company, from 0 to 1.</param>
    /// <param name="postings">The movements.</param>
    /// <param name="offsets">The intragroup balances.</param>
    /// <returns>The accounts by code and the eliminations.</returns>
    public static (IReadOnlyList<CorporateConsolidationLine> Lines, IReadOnlyList<CorporateConsolidationElimination> Eliminations) Calculate(
        CorporateConsolidationRun run,
        IReadOnlyDictionary<Guid, decimal> shares,
        IEnumerable<ConsolidationPosting> postings,
        IEnumerable<ConsolidationOffset> offsets)
    {
        ArgumentNullException.ThrowIfNull(run);
        ArgumentNullException.ThrowIfNull(shares);
        ArgumentNullException.ThrowIfNull(postings);
        ArgumentNullException.ThrowIfNull(offsets);
        var lines = new Dictionary<string, CorporateConsolidationLine>(StringComparer.Ordinal);
        var breakdown = new Dictionary<string, Dictionary<Guid, (decimal Debit, decimal Credit)>>(StringComparer.Ordinal);
        foreach (var posting in postings)
        {
            var line = LineOf(run, lines, posting.Account);
            var share = shares[posting.CompanyId];
            var debit = posting.Debit * share;
            var credit = posting.Credit * share;
            line.AggregatedDebit += debit;
            line.AggregatedCredit += credit;
            if (!breakdown.TryGetValue(line.AccountCode, out var companies))
            {
                companies = [];
                breakdown[line.AccountCode] = companies;
            }

            var (heldDebit, heldCredit) = companies.GetValueOrDefault(posting.CompanyId);
            companies[posting.CompanyId] = (heldDebit + debit, heldCredit + credit);
        }

        var eliminations = new List<CorporateConsolidationElimination>();
        foreach (var offset in offsets)
        {
            var amount = JournalAmounts.Ledger(offset.Amount);
            if (amount <= 0m)
            {
                continue;
            }

            LineOf(run, lines, offset.Debit).EliminationDebit += amount;
            LineOf(run, lines, offset.Credit).EliminationCredit += amount;
            eliminations.Add(new CorporateConsolidationElimination
            {
                RunId = run.Id,
                IntercompanyTransactionId = offset.TransactionId,
                EliminationType = offset.Type,
                DebitAccountCode = offset.Debit.Code,
                CreditAccountCode = offset.Credit.Code,
                Amount = amount,
                Description = offset.Description,
            });
        }

        foreach (var line in lines.Values)
        {
            line.AggregatedDebit = JournalAmounts.Ledger(line.AggregatedDebit);
            line.AggregatedCredit = JournalAmounts.Ledger(line.AggregatedCredit);
            line.ConsolidatedDebit = line.AggregatedDebit + line.EliminationDebit;
            line.ConsolidatedCredit = line.AggregatedCredit + line.EliminationCredit;
            if (breakdown.TryGetValue(line.AccountCode, out var companies))
            {
                line.CompanyBreakdown = [.. companies.Select(c => new CorporateConsolidationShare(c.Key, JournalAmounts.Ledger(c.Value.Debit), JournalAmounts.Ledger(c.Value.Credit)))];
            }
        }

        run.TotalRevenue = -Net(lines.Values, LedgerAccountTypes.Revenue);
        run.TotalExpenses = Net(lines.Values, LedgerAccountTypes.Expense, LedgerAccountTypes.Cogs);
        run.TotalAssets = Net(lines.Values, LedgerAccountTypes.Asset, LedgerAccountTypes.Wip);
        run.TotalLiabilities = -Net(lines.Values, LedgerAccountTypes.Liability);
        run.TotalEquity = -Net(lines.Values, LedgerAccountTypes.Equity);
        return ([.. lines.Values.OrderBy(l => l.AccountCode, StringComparer.Ordinal)], eliminations);
    }

    /// <summary>Whether the assets equal the liabilities, the equity and the result.</summary>
    /// <param name="run">The run.</param>
    /// <returns><see langword="true"/> when the difference is below a cent.</returns>
    public static bool IsBalanced(CorporateConsolidationRun run)
    {
        ArgumentNullException.ThrowIfNull(run);
        return Math.Abs(run.TotalAssets - (run.TotalLiabilities + run.TotalEquity + run.TotalRevenue - run.TotalExpenses)) < BalanceTolerance;
    }

    private static decimal Net(IEnumerable<CorporateConsolidationLine> lines, params string[] types) =>
        lines.Where(l => types.Contains(l.AccountType, StringComparer.Ordinal)).Sum(l => l.ConsolidatedDebit - l.ConsolidatedCredit);

    private static CorporateConsolidationLine LineOf(CorporateConsolidationRun run, Dictionary<string, CorporateConsolidationLine> lines, ConsolidationAccount account)
    {
        if (!lines.TryGetValue(account.Code, out var line))
        {
            line = new CorporateConsolidationLine
            {
                RunId = run.Id,
                AccountCode = account.Code,
                AccountName = account.Name,
                AccountType = account.Type,
                NormalBalance = account.NormalBalance,
            };
            lines[account.Code] = line;
        }

        return line;
    }
}
