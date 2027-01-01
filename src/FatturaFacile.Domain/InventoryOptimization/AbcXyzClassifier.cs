// <copyright file="AbcXyzClassifier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.InventoryOptimization;

/// <summary>The abc xyz classifier.</summary>
public static class AbcXyzClassifier
{
    private const double Tolerance = 1e-9;

    /// <summary>Runs the classify abc operation.</summary>
    /// <param name="metrics">The metrics.</param>
    /// <param name="aPct">The a pct.</param>
    /// <param name="bPct">The b pct.</param>
    /// <returns>The result.</returns>
    public static IReadOnlyDictionary<Guid, AbcRank> ClassifyAbc(IReadOnlyDictionary<Guid, double> metrics, double aPct, double bPct)
    {
        ArgumentNullException.ThrowIfNull(metrics);
        var entries = metrics.Select(p => (p.Key, Metric: Math.Max(0, p.Value))).OrderByDescending(e => e.Metric).ThenBy(e => e.Key).ToList();
        var total = entries.Sum(e => e.Metric);
        var result = new Dictionary<Guid, AbcRank>();
        var running = 0d;
        var hasA = false;
        var index = 0;
        while (index < entries.Count)
        {
            var end = index;
            while (end + 1 < entries.Count && Math.Abs(entries[end + 1].Metric - entries[index].Metric) < Tolerance)
            {
                end++;
            }

            var metric = entries[index].Metric;
            running += metric * (end - index + 1);
            var share = total > 0 ? running / total * 100 : 100;
            var abc = ClassOf(metric, share, aPct, bPct, hasA);
            hasA = hasA || string.Equals(abc, "A", StringComparison.Ordinal);
            for (var position = index; position <= end; position++)
            {
                result[entries[position].Key] = new AbcRank(abc, Math.Round(share, 4, MidpointRounding.AwayFromZero), entries[position].Metric);
            }

            index = end + 1;
        }

        return result;
    }

    /// <summary>Runs the classify xyz operation.</summary>
    /// <param name="profile">The profile.</param>
    /// <param name="xMaxCv">The x max cv.</param>
    /// <param name="yMaxCv">The y max cv.</param>
    /// <param name="intermittentZeroRatio">The intermittent zero ratio.</param>
    /// <returns>The result.</returns>
    public static string ClassifyXyz(DemandProfile profile, double xMaxCv, double yMaxCv, double intermittentZeroRatio)
    {
        ArgumentNullException.ThrowIfNull(profile);
        return profile.Mean <= 0 || IsIntermittent(profile, intermittentZeroRatio)
            ? "Z"
            : ByVariation(profile.CoefficientOfVariation, xMaxCv, yMaxCv);
    }

    /// <summary>Runs the is intermittent operation.</summary>
    /// <param name="profile">The profile.</param>
    /// <param name="intermittentZeroRatio">The intermittent zero ratio.</param>
    /// <returns>The result.</returns>
    public static bool IsIntermittent(DemandProfile profile, double intermittentZeroRatio)
    {
        ArgumentNullException.ThrowIfNull(profile);
        return profile.NonZeroPeriods > 0 && profile.ZeroRatio >= intermittentZeroRatio;
    }

    private static string ClassOf(double metric, double share, double aPct, double bPct, bool hasA)
    {
        if (metric <= 0)
        {
            return "C";
        }

        // The largest contributor is always an A item, even when it alone exceeds the A share.
        return !hasA || share <= aPct + Tolerance ? "A" : Pick(share, aPct + bPct, "B", "C");
    }

    private static string Pick(double value, double limit, string within, string beyond) => value <= limit + Tolerance ? within : beyond;

    private static string ByVariation(double variation, double xMaxCv, double yMaxCv) =>
        variation <= xMaxCv ? "X" : Pick(variation, yMaxCv, "Y", "Z");
}
