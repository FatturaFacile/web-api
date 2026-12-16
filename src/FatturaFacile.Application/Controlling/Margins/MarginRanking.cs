// <copyright file="MarginRanking.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Controlling.Common;

namespace FatturaFacile.Application.Controlling.Margins;

/// <summary>Ranks the rows by net revenue and gives them their ABC class.</summary>
public static class MarginRanking
{
    /// <summary>Ranks the rows.</summary>
    /// <param name="rows">The rows.</param>
    /// <returns>The rows by net revenue, the largest first, with the cumulative share and the class.</returns>
    public static IReadOnlyList<MarginRowDto> Classify(IEnumerable<MarginRowDto> rows)
    {
        ArgumentNullException.ThrowIfNull(rows);
        var ranked = rows.OrderByDescending(r => r.Metrics.NetRevenue).ThenBy(r => r.Key, StringComparer.Ordinal).ToList();
        var total = ranked.Sum(r => Math.Max(0m, r.Metrics.NetRevenue));
        var cumulative = 0m;
        for (var index = 0; index < ranked.Count; index++)
        {
            var before = total > 0m ? cumulative / total * 100m : 100m;
            cumulative += Math.Max(0m, ranked[index].Metrics.NetRevenue);
            ranked[index] = ranked[index] with
            {
                CumulativeShare = ControllingMath.Ratio(total > 0m ? cumulative / total * 100m : 100m),
                AbcClass = ClassOf(before),
            };
        }

        return ranked;
    }

    private static string ClassOf(decimal shareBefore) => shareBefore switch
    {
        < 80m => "A",
        < 95m => "B",
        _ => "C",
    };
}
