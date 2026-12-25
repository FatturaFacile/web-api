// <copyright file="DssLedgerMath.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>Sums of the ledger facts.</summary>
public static class DssLedgerMath
{
    /// <summary>The sign that turns debit minus credit into the natural sign of a category.</summary>
    /// <param name="category">The category.</param>
    /// <returns>Minus one for revenue and payables, else one.</returns>
    public static int Sign(DssCategory category) => category is DssCategory.Revenue or DssCategory.Payable ? -1 : 1;

    /// <summary>Tells whether a fact counts: closing lines never count in the income statement.</summary>
    /// <param name="fact">The fact.</param>
    /// <returns><see langword="true"/> when counted.</returns>
    public static bool Counts(DssFact fact)
    {
        ArgumentNullException.ThrowIfNull(fact);
        return !fact.IsClosing || !DssAccountClassifier.IsProfitAndLoss(fact.Category);
    }

    /// <summary>The movements of a range.</summary>
    /// <param name="facts">The facts.</param>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <returns>The movements.</returns>
    public static DssMovements Movements(IEnumerable<DssFact> facts, DateOnly from, DateOnly to)
    {
        ArgumentNullException.ThrowIfNull(facts);
        var totals = facts
            .Where(f => f.Date >= from && f.Date <= to && Counts(f))
            .GroupBy(f => f.Category)
            .ToDictionary(g => g.Key, g => Math.Round(g.Sum(f => f.Amount ?? 0m) * Sign(g.Key), 4, MidpointRounding.AwayFromZero));

        return new DssMovements(
            totals.GetValueOrDefault(DssCategory.Revenue),
            totals.GetValueOrDefault(DssCategory.Cogs),
            totals.GetValueOrDefault(DssCategory.Opex),
            totals.GetValueOrDefault(DssCategory.Depreciation),
            totals.GetValueOrDefault(DssCategory.Cash),
            totals.GetValueOrDefault(DssCategory.Receivable),
            totals.GetValueOrDefault(DssCategory.Payable),
            totals.GetValueOrDefault(DssCategory.Inventory));
    }

    /// <summary>The monthly series of a range, oldest first; months without lines are left out.</summary>
    /// <param name="facts">The facts.</param>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <returns>The movements per month.</returns>
    public static IReadOnlyList<DssMovements> Monthly(IReadOnlyList<DssFact> facts, DateOnly from, DateOnly to)
    {
        ArgumentNullException.ThrowIfNull(facts);
        return
        [
            .. facts
                .Where(f => f.Date >= from && f.Date <= to)
                .GroupBy(f => (f.Date.Year, f.Date.Month))
                .OrderBy(g => g.Key)
                .Select(g => Movements(g, from, to)),
        ];
    }

    /// <summary>A percentage with two decimals, zero when the whole is zero.</summary>
    /// <param name="part">The part.</param>
    /// <param name="whole">The whole.</param>
    /// <returns>The percentage.</returns>
    public static decimal Percent(decimal part, decimal whole) => whole == 0m ? 0m : Math.Round(part / whole * 100m, 2, MidpointRounding.AwayFromZero);
}
