// <copyright file="BudgetSpread.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Budgeting.Common;
using FatturaFacile.Application.Budgeting.Versions;
using FatturaFacile.Domain.Budgeting;

namespace FatturaFacile.Application.Budgeting.Lines;

/// <summary>
/// Allocation of an amount over a range of periods: evenly, by the seasonal weights of the version or by explicit percentages.
/// The result always adds up to the amount to the cent: every period is rounded and the last one takes the rounding remainder.
/// </summary>
public static class BudgetSpread
{
    private const decimal Tolerance = 0.01m;

    /// <summary>Spreads an amount.</summary>
    /// <param name="total">The amount, truncated to the cent.</param>
    /// <param name="from">The first period.</param>
    /// <param name="to">The last period.</param>
    /// <param name="method">The allocation rule.</param>
    /// <param name="seasonalWeights">The twelve weights of the version.</param>
    /// <param name="percentages">One percentage per period of the range.</param>
    /// <returns>The amount of each period of the range.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The amount cannot be allocated as asked.</exception>
    public static IReadOnlyDictionary<int, decimal> Spread(
        decimal total,
        int from,
        int to,
        string method,
        IReadOnlyList<decimal>? seasonalWeights = null,
        IReadOnlyList<decimal>? percentages = null)
    {
        if (from < 1 || to > 12 || from > to)
        {
            throw BudgetErrors.SpreadRange();
        }

        var count = to - from + 1;
        var weights = method switch
        {
            BudgetSpreadMethods.Even => [.. Enumerable.Repeat(1m, count)],
            BudgetSpreadMethods.Seasonal => Seasonal(from, count, seasonalWeights),
            BudgetSpreadMethods.Percentage => Percentages(count, percentages),
            _ => throw BudgetErrors.SpreadMethod(),
        };

        return Allocate(Math.Round(total, 2, MidpointRounding.ToZero), from, weights);
    }

    private static Dictionary<int, decimal> Allocate(decimal total, int from, decimal[] weights)
    {
        var sum = weights.Sum();
        var result = new Dictionary<int, decimal>();
        var allocated = 0m;
        for (var index = 0; index < weights.Length; index++)
        {
            // A share rounded up never takes more than what is left, so tiny amounts cannot leave the last period negative.
            var amount = index == weights.Length - 1
                ? total - allocated
                : Math.Min(BudgetNumbers.Round(total * weights[index] / sum, 2), total - allocated);
            allocated += amount;
            result[from + index] = amount;
        }

        return result;
    }

    private static decimal[] Seasonal(int from, int count, IReadOnlyList<decimal>? weights)
    {
        if (weights is null)
        {
            throw BudgetErrors.NoSeasonalWeights();
        }

        decimal[] selected = [.. BudgetVersionRules.Weights(weights).Skip(from - 1).Take(count)];
        return selected.Sum() <= 0m ? throw BudgetErrors.WeightsInvalid("spread_method") : selected;
    }

    private static decimal[] Percentages(int count, IReadOnlyList<decimal>? values)
    {
        if (values is null || values.Count != count)
        {
            throw BudgetErrors.PercentagesCount(count);
        }

        decimal[] clean = [.. values.Select(p => Math.Round(p, 4, MidpointRounding.ToZero))];
        return clean.Any(p => p < 0m) || Math.Abs(clean.Sum() - 100m) > Tolerance ? throw BudgetErrors.PercentagesSum() : clean;
    }
}
