// <copyright file="BudgetMath.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Controlling.Allocations;
using FatturaFacile.Application.Controlling.Common;
using FatturaFacile.Domain.Controlling;

namespace FatturaFacile.Application.Controlling.Budgets;

/// <summary>The arithmetic of the plans: monthly shapes, uplifts, the matching of actuals to lines and the forecast of the open months.</summary>
public static class BudgetMath
{
    /// <summary>Gives the factor of an uplift percentage.</summary>
    /// <param name="upliftPercent">The percentage.</param>
    /// <returns>The factor.</returns>
    public static decimal Factor(decimal upliftPercent) => 1m + (upliftPercent / 100m);

    /// <summary>Totals the postings by month.</summary>
    /// <param name="entries">The postings.</param>
    /// <returns>The amounts, January first.</returns>
    public static IReadOnlyList<decimal> Monthly(IEnumerable<ControllingLedgerEntry> entries) => Monthly(entries, e => e.Amount);

    /// <summary>Totals a figure of the postings by month.</summary>
    /// <param name="entries">The postings.</param>
    /// <param name="value">The figure.</param>
    /// <returns>The totals, January first.</returns>
    public static IReadOnlyList<decimal> Monthly(IEnumerable<ControllingLedgerEntry> entries, Func<ControllingLedgerEntry, decimal> value)
    {
        ArgumentNullException.ThrowIfNull(entries);
        ArgumentNullException.ThrowIfNull(value);
        var months = new decimal[12];
        foreach (var entry in entries.Where(e => e.FiscalMonth is >= 1 and <= 12))
        {
            months[entry.FiscalMonth - 1] += value(entry);
        }

        return months;
    }

    /// <summary>Spreads an annual total by weights; equal months when the weights say nothing.</summary>
    /// <param name="total">The total.</param>
    /// <param name="weights">The weights.</param>
    /// <returns>The months, January first.</returns>
    public static IReadOnlyList<decimal> Distribute(decimal total, IReadOnlyList<decimal> weights)
    {
        ArgumentNullException.ThrowIfNull(weights);
        var usable = weights.Count == 12 && weights.Sum() > 0m ? weights : [.. Enumerable.Repeat(1m, 12)];
        return AllocationSpread.Spread(ControllingMath.Amount(total), usable);
    }

    /// <summary>
    /// Gives each posting to the line that matches it on the most dimensions (the first one on a tie), so that a general line never
    /// counts again what a detailed one already holds.
    /// </summary>
    /// <param name="lines">The lines.</param>
    /// <param name="entries">The postings.</param>
    /// <returns>The postings by line.</returns>
    public static ILookup<Guid, ControllingLedgerEntry> Assign(IReadOnlyList<ControllingBudgetLine> lines, IEnumerable<ControllingLedgerEntry> entries)
    {
        ArgumentNullException.ThrowIfNull(lines);
        ArgumentNullException.ThrowIfNull(entries);
        var ranked = lines.OrderByDescending(Specificity).ToList();
        return entries
            .Select(entry => (Entry: entry, Line: ranked.Find(line => Matches(line, entry))))
            .Where(pair => pair.Line is not null)
            .ToLookup(pair => pair.Line!.Id, pair => pair.Entry);
    }

    /// <summary>
    /// Forecasts a line: the closed months are the actuals, the open ones an override, the budget itself or the average of the last
    /// closed months (up to three).
    /// </summary>
    /// <param name="line">The budget line.</param>
    /// <param name="actuals">The postings of the line.</param>
    /// <param name="cutoff">The last closed month.</param>
    /// <param name="method">The projection method.</param>
    /// <param name="overrides">The amounts chosen by the planner, by month.</param>
    /// <returns>The months and the quantity.</returns>
    public static (IReadOnlyList<decimal> Months, decimal Quantity) Forecast(
        ControllingBudgetLine line,
        IReadOnlyCollection<ControllingLedgerEntry> actuals,
        int cutoff,
        string method,
        IReadOnlyDictionary<int, decimal>? overrides)
    {
        ArgumentNullException.ThrowIfNull(line);
        ArgumentNullException.ThrowIfNull(actuals);
        ArgumentOutOfRangeException.ThrowIfLessThan(cutoff, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(cutoff, 12);
        var amounts = Monthly(actuals);
        var quantities = Monthly(actuals, e => e.Quantity);
        var window = Math.Min(3, cutoff);
        var rate = ControllingMath.Amount(amounts.Take(cutoff).TakeLast(window).Sum() / window);
        var rateQuantity = ControllingMath.Amount(quantities.Take(cutoff).TakeLast(window).Sum() / window);
        var budget = line.GetMonths();
        var months = new decimal[12];
        var quantity = 0m;
        for (var month = 1; month <= 12; month++)
        {
            var index = month - 1;
            if (month <= cutoff)
            {
                months[index] = ControllingMath.Amount(amounts[index]);
                quantity += quantities[index];
            }
            else if (overrides is not null && overrides.TryGetValue(month, out var chosen))
            {
                months[index] = ControllingMath.Amount(chosen);
            }
            else if (string.Equals(method, BudgetContract.BudgetMethod, StringComparison.Ordinal))
            {
                months[index] = budget[index];
                quantity += line.TargetQuantity / 12m;
            }
            else
            {
                months[index] = rate;
                quantity += rateQuantity;
            }
        }

        return (months, ControllingMath.Amount(quantity));
    }

    private static int Specificity(ControllingBudgetLine line) =>
        new[] { line.CostCenterId, line.JobId, line.ProductFamilyId, line.CustomerId, line.SalesAgentId }.Count(id => id is not null)
        + (line.AccountCode is null ? 0 : 1);

    private static bool Matches(ControllingBudgetLine line, ControllingLedgerEntry entry) =>
        string.Equals(line.NatureType, entry.NatureType, StringComparison.Ordinal)
        && (line.AccountCode is null || string.Equals(line.AccountCode, entry.AccountCode, StringComparison.Ordinal))
        && Fits(
            (line.CostCenterId, entry.CostCenterId),
            (line.JobId, entry.JobId),
            (line.ProductFamilyId, entry.ProductFamilyId),
            (line.CustomerId, entry.CustomerId),
            (line.SalesAgentId, entry.SalesAgentId));

    private static bool Fits(params ReadOnlySpan<(Guid? Wanted, Guid? Actual)> dimensions)
    {
        foreach (var (wanted, actual) in dimensions)
        {
            if (wanted is not null && wanted != actual)
            {
                return false;
            }
        }

        return true;
    }
}
