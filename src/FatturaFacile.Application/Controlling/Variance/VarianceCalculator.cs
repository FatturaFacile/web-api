// <copyright file="VarianceCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Controlling.Common;

namespace FatturaFacile.Application.Controlling.Variance;

/// <summary>The arithmetic of the variance analysis and of the margin bridge.</summary>
public static class VarianceCalculator
{
    private const string Delta = "delta";

    private const string Total = "total";

    private static readonly string[] CostOfGoods = ["direct_material", "direct_labor"];

    /// <summary>Gets the figures of an absent group.</summary>
    public static VarianceFigureDto Empty { get; } = new(0m, 0m, 0m);

    /// <summary>Totals amounts into revenue, cost and margin by group.</summary>
    /// <param name="amounts">The amounts with their group and nature.</param>
    /// <returns>The figures by group.</returns>
    public static IReadOnlyDictionary<string, VarianceFigureDto> Group(IEnumerable<(string Key, string Nature, decimal Amount)> amounts)
    {
        ArgumentNullException.ThrowIfNull(amounts);
        return amounts.GroupBy(a => a.Key, StringComparer.Ordinal).ToDictionary(
            g => g.Key,
            g =>
            {
                var revenue = ControllingMath.Amount(g.Where(a => IsRevenue(a.Nature)).Sum(a => a.Amount));
                var cost = ControllingMath.Amount(g.Where(a => !IsRevenue(a.Nature)).Sum(a => a.Amount));
                return new VarianceFigureDto(revenue, cost, revenue - cost);
            },
            StringComparer.Ordinal);
    }

    /// <summary>Adds the groups of two sets of figures.</summary>
    /// <param name="first">The first set.</param>
    /// <param name="second">The second set.</param>
    /// <returns>The sum by group.</returns>
    public static IReadOnlyDictionary<string, VarianceFigureDto> Add(IReadOnlyDictionary<string, VarianceFigureDto> first, IReadOnlyDictionary<string, VarianceFigureDto> second)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);
        return first.Keys.Union(second.Keys, StringComparer.Ordinal).ToDictionary(
            key => key,
            key =>
            {
                var a = first.GetValueOrDefault(key) ?? Empty;
                var b = second.GetValueOrDefault(key) ?? Empty;
                return new VarianceFigureDto(a.Revenue + b.Revenue, a.Cost + b.Cost, a.Margin + b.Margin);
            },
            StringComparer.Ordinal);
    }

    /// <summary>Totals amounts into the figures of one end of the bridge.</summary>
    /// <param name="amounts">The amounts with their nature and the quantity they sold.</param>
    /// <returns>The figures.</returns>
    public static BridgeFiguresDto Figures(IReadOnlyCollection<(string Nature, decimal Amount, decimal Quantity)> amounts)
    {
        ArgumentNullException.ThrowIfNull(amounts);
        var revenue = ControllingMath.Amount(amounts.Where(a => IsRevenue(a.Nature)).Sum(a => a.Amount));
        var cogs = ControllingMath.Amount(amounts.Where(a => IsCogs(a.Nature)).Sum(a => a.Amount));
        var overhead = ControllingMath.Amount(amounts.Where(a => !IsRevenue(a.Nature) && !IsCogs(a.Nature)).Sum(a => a.Amount));
        var quantity = ControllingMath.Amount(amounts.Where(a => IsRevenue(a.Nature)).Sum(a => a.Quantity));
        return new BridgeFiguresDto(revenue, cogs, overhead, quantity, revenue - cogs - overhead);
    }

    /// <summary>
    /// Walks from the budget margin to the actual margin through the volume, price and mix, direct cost and overhead effects. The
    /// rounding of the four effects is booked on the largest one, so that the walk is exact.
    /// </summary>
    /// <param name="budget">The budget figures.</param>
    /// <param name="actual">The actual figures.</param>
    /// <returns>The steps and the rounding booked; the labels are the keys.</returns>
    public static (IReadOnlyList<BridgeStepDto> Steps, decimal Residual) Bridge(BridgeFiguresDto budget, BridgeFiguresDto actual)
    {
        ArgumentNullException.ThrowIfNull(budget);
        ArgumentNullException.ThrowIfNull(actual);
        var flex = budget.Quantity == 0m ? 1m : actual.Quantity / budget.Quantity;
        var unitMargin = ControllingMath.Divide(budget.Revenue - budget.Cogs, budget.Quantity);
        (string Key, decimal Value)[] effects =
        [
            ("volume", ControllingMath.Amount((actual.Quantity - budget.Quantity) * unitMargin)),
            ("price_mix", actual.Revenue - ControllingMath.Amount(budget.Revenue * flex)),
            ("direct_cogs", ControllingMath.Amount(budget.Cogs * flex) - actual.Cogs),
            ("overhead_opex", budget.Overhead - actual.Overhead),
        ];
        var residual = actual.Margin - budget.Margin - effects.Sum(e => e.Value);
        if (residual != 0m)
        {
            var largest = 0;
            for (var index = 1; index < effects.Length; index++)
            {
                if (Math.Abs(effects[index].Value) > Math.Abs(effects[largest].Value))
                {
                    largest = index;
                }
            }

            effects[largest].Value += residual;
        }

        List<BridgeStepDto> steps = [new("budget_margin", "budget_margin", budget.Margin, Total)];
        steps.AddRange(effects.Select(e => new BridgeStepDto(e.Key, e.Key, e.Value, Delta, e.Value >= 0m)));
        steps.Add(new("actual_margin", "actual_margin", actual.Margin, Total));
        return (steps, residual);
    }

    /// <summary>Tells whether a nature is direct material or labor.</summary>
    /// <param name="nature">The nature.</param>
    /// <returns>True for a direct cost.</returns>
    private static bool IsCogs(string nature) => CostOfGoods.Contains(nature, StringComparer.Ordinal);

    private static bool IsRevenue(string nature) => string.Equals(nature, ControllingContract.RevenueNature, StringComparison.Ordinal);
}
