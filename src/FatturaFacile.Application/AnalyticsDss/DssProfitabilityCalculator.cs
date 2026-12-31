// <copyright file="DssProfitabilityCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>Ranks entities by net operating profit and draws the Pareto cut-off and the whale curve.</summary>
public static class DssProfitabilityCalculator
{
    private const decimal CostOfCapitalRate = 0.06m;
    private const decimal ParetoShare = 0.8m;

    /// <summary>Computes the matrix.</summary>
    /// <param name="inputs">The entities.</param>
    /// <returns>The matrix.</returns>
    public static DssMatrixResult Calculate(IReadOnlyList<DssProfitabilityInput> inputs)
    {
        ArgumentNullException.ThrowIfNull(inputs);
        var ranked = inputs
            .Select(Row)
            .OrderByDescending(r => r.NetOperatingProfit)
            .ThenBy(r => r.Key, StringComparer.Ordinal)
            .ToList();
        var totalProfit = ranked.Sum(r => r.NetOperatingProfit);
        var totalRevenue = ranked.Sum(r => r.NetRevenue);
        var positive = ranked.Sum(r => Math.Max(r.NetOperatingProfit, 0m));
        List<DssWhalePointDto> curve = [];
        var cumulative = 0m;
        var revenue = 0m;
        var gained = 0m;
        var cutoff = 0;

        for (var index = 0; index < ranked.Count; index++)
        {
            var row = ranked[index];
            cumulative += row.NetOperatingProfit;
            revenue += Math.Max(row.NetRevenue, 0m);
            gained += Math.Max(row.NetOperatingProfit, 0m);
            if (cutoff == 0 && positive > 0m && gained >= positive * ParetoShare)
            {
                cutoff = index + 1;
            }

            curve.Add(new DssWhalePointDto
            {
                Rank = index + 1,
                Key = row.Key,
                Label = row.Label,
                NetOperatingProfit = row.NetOperatingProfit,
                CumulativeProfit = Round(cumulative),
                CumulativeProfitPct = totalProfit == 0m ? 0m : Round(cumulative / totalProfit * 100m),
                CumulativeRevenuePct = totalRevenue > 0m ? Round(revenue / totalRevenue * 100m) : 0m,
                EntityPct = Round((index + 1) * 100m / ranked.Count),
            });
        }

        var rows = ranked
            .Select((r, index) => r with
            {
                Rank = index + 1,
                InParetoCore = r.NetOperatingProfit > 0m && index + 1 <= cutoff,
                IsValueDestroying = r.NetOperatingProfit < 0m,
            })
            .ToList();
        var totals = new Dictionary<string, decimal>(StringComparer.Ordinal)
        {
            ["net_revenue"] = Round(totalRevenue),
            ["gross_margin"] = Round(rows.Sum(r => r.GrossMargin)),
            ["contribution_margin_1"] = Round(rows.Sum(r => r.ContributionMarginOne)),
            ["contribution_margin_2"] = Round(rows.Sum(r => r.ContributionMarginTwo)),
            ["ebitda"] = Round(rows.Sum(r => r.Ebitda)),
            ["net_operating_profit"] = Round(totalProfit),
            ["net_margin_pct"] = Percent(totalProfit, totalRevenue),
        };

        return new DssMatrixResult(rows, curve, totals, cutoff);
    }

    private static DssMatrixRowDto Row(DssProfitabilityInput input)
    {
        var net = input.GrossRevenue - input.Discounts;
        var grossMargin = net - input.Cogs;
        var second = grossMargin - input.DirectOpex;
        var ebitda = second - input.AllocatedOverhead;
        var delay = net > 0m ? net * (input.AveragePaymentDelayDays / 365m) * CostOfCapitalRate : 0m;
        var profit = ebitda - input.Depreciation - delay;

        return new DssMatrixRowDto
        {
            Key = input.Key,
            Label = input.Label,
            GrossRevenue = Round(input.GrossRevenue),
            Discounts = Round(input.Discounts),
            NetRevenue = Round(net),
            Cogs = Round(input.Cogs),
            GrossMargin = Round(grossMargin),
            GrossMarginPct = Percent(grossMargin, net),
            ContributionMarginOne = Round(grossMargin),
            ContributionMarginTwo = Round(second),
            Ebitda = Round(ebitda),
            PaymentDelayCost = Round(delay),
            NetOperatingProfit = Round(profit),
            NetMarginPct = Percent(profit, net),
        };
    }

    private static decimal Percent(decimal part, decimal whole) => whole == 0m ? 0m : Round(part / whole * 100m);

    private static decimal Round(decimal value) => Math.Round(value, 4, MidpointRounding.AwayFromZero);
}
