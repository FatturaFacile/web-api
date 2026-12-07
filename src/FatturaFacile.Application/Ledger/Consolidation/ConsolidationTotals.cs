// <copyright file="ConsolidationTotals.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Reports;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// The totals of the consolidated statements that a run keeps: assets, liabilities, equity, revenue, cost of goods sold, expenses and net
/// income (amounts as text with four decimals) and whether the consolidated figures balance.
/// </summary>
public static class ConsolidationTotals
{
    private static readonly string[] Assets = [LedgerAccountTypes.Asset, LedgerAccountTypes.Wip];
    private static readonly string[] Liabilities = [LedgerAccountTypes.Liability];
    private static readonly string[] Equity = [LedgerAccountTypes.Equity];
    private static readonly string[] Revenue = [LedgerAccountTypes.Revenue];
    private static readonly string[] CostOfGoodsSold = [LedgerAccountTypes.Cogs];
    private static readonly string[] Expenses = [LedgerAccountTypes.Expense];

    /// <summary>
    /// Builds the totals.
    /// </summary>
    /// <param name="movements">The movements of the group chart.</param>
    /// <returns>The totals by name.</returns>
    public static IReadOnlyDictionary<string, object> Build(IReadOnlyList<AccountMovement> movements)
    {
        ArgumentNullException.ThrowIfNull(movements);
        var revenue = StatementSections.Total(movements, Revenue, creditNormal: true);
        var costOfGoodsSold = StatementSections.Total(movements, CostOfGoodsSold, creditNormal: false);
        var expenses = StatementSections.Total(movements, Expenses, creditNormal: false);
        return new Dictionary<string, object>(StringComparer.Ordinal)
        {
            ["total_assets"] = ConsolidationNumbers.Text(StatementSections.Total(movements, Assets, creditNormal: false)),
            ["total_liabilities"] = ConsolidationNumbers.Text(StatementSections.Total(movements, Liabilities, creditNormal: true)),
            ["total_equity"] = ConsolidationNumbers.Text(StatementSections.Total(movements, Equity, creditNormal: true)),
            ["revenue"] = ConsolidationNumbers.Text(revenue),
            ["cost_of_goods_sold"] = ConsolidationNumbers.Text(costOfGoodsSold),
            ["expenses"] = ConsolidationNumbers.Text(expenses),
            ["net_income"] = ConsolidationNumbers.Text(revenue - costOfGoodsSold - expenses),
            ["is_balanced"] = decimal.Round(movements.Sum(m => m.Net), 2, MidpointRounding.AwayFromZero) == 0m,
        };
    }
}
