// <copyright file="BudgetReforecast.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Budgeting.Common;
using FatturaFacile.Domain.Budgeting;

namespace FatturaFacile.Application.Budgeting.Revisions;

/// <summary>The amounts of the open periods of a reforecast.</summary>
public static class BudgetReforecast
{
    /// <summary>
    /// Computes the open periods. <see cref="BudgetReforecastModes.KeepRemaining"/> keeps the base amounts; otherwise what
    /// is left of the annual base amount after the closed periods (never below zero) is spread in the proportion of the
    /// base, evenly when the base has nothing there.
    /// </summary>
    /// <param name="baseAmounts">The base amount per period.</param>
    /// <param name="openPeriods">The open periods.</param>
    /// <param name="mode">The mode.</param>
    /// <param name="closedTotal">The actuals of the closed periods.</param>
    /// <param name="factor">The adjustment factor.</param>
    /// <returns>The amount per open period.</returns>
    public static IReadOnlyDictionary<int, decimal> Open(
        IReadOnlyDictionary<int, decimal> baseAmounts,
        IReadOnlyList<int> openPeriods,
        string mode,
        decimal closedTotal,
        decimal factor)
    {
        ArgumentNullException.ThrowIfNull(baseAmounts);
        ArgumentNullException.ThrowIfNull(openPeriods);
        if (string.Equals(mode, BudgetReforecastModes.KeepRemaining, StringComparison.Ordinal))
        {
            return openPeriods.ToDictionary(p => p, p => BudgetNumbers.Round(baseAmounts.GetValueOrDefault(p) * factor, 2));
        }

        var remaining = BudgetNumbers.Round(Math.Max(baseAmounts.Values.Sum() - closedTotal, 0m) * factor, 2);
        decimal[] weights = [.. openPeriods.Select(p => Math.Max(baseAmounts.GetValueOrDefault(p), 0m))];
        var sum = weights.Sum();
        var result = new Dictionary<int, decimal>();
        var allocated = 0m;
        for (var index = 0; index < openPeriods.Count; index++)
        {
            var share = sum > 0m ? remaining * weights[index] / sum : remaining / openPeriods.Count;
            var amount = index == openPeriods.Count - 1
                ? remaining - allocated
                : Math.Min(BudgetNumbers.Round(share, 2), remaining - allocated);
            allocated += amount;
            result[openPeriods[index]] = amount;
        }

        return result;
    }
}
