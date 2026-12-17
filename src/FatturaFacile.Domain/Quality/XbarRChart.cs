// <copyright file="XbarRChart.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Quality;

/// <summary>X-bar / R control chart with the process capability.</summary>
/// <param name="Points">The subgroups.</param>
/// <param name="CenterLine">The mean of the subgroup means.</param>
/// <param name="Ucl">The upper control limit.</param>
/// <param name="Lcl">The lower control limit.</param>
/// <param name="RangeCenter">The mean range.</param>
/// <param name="RangeUcl">The upper control limit of the range.</param>
/// <param name="RangeLcl">The lower control limit of the range.</param>
/// <param name="Sigma">The sample standard deviation of all values.</param>
/// <param name="Mean">The mean of all values.</param>
/// <param name="Cp">The capability.</param>
/// <param name="Cpk">The centred capability.</param>
/// <param name="OutOfSpecPct">The share of values outside the specification limits.</param>
/// <param name="SampleCount">The number of values.</param>
/// <param name="SubgroupCount">The number of subgroups.</param>
public sealed record XbarRChart(
    IReadOnlyList<XbarRPoint> Points,
    decimal? CenterLine,
    decimal? Ucl,
    decimal? Lcl,
    decimal? RangeCenter,
    decimal? RangeUcl,
    decimal? RangeLcl,
    decimal? Sigma,
    decimal? Mean,
    decimal? Cp,
    decimal? Cpk,
    decimal OutOfSpecPct,
    int SampleCount,
    int SubgroupCount)
{
    private const int Decimals = 5;

    /// <summary>A2, D3 and D4 of the subgroup sizes 2 to 10.</summary>
    private static readonly (decimal A2, decimal D3, decimal D4)[] Constants =
    [
        (1.880m, 0m, 3.267m),
        (1.023m, 0m, 2.574m),
        (0.729m, 0m, 2.282m),
        (0.577m, 0m, 2.114m),
        (0.483m, 0m, 2.004m),
        (0.419m, 0.076m, 1.924m),
        (0.373m, 0.136m, 1.864m),
        (0.337m, 0.184m, 1.816m),
        (0.308m, 0.223m, 1.777m),
    ];

    /// <summary>Analyses the subgroups; empty ones are skipped.</summary>
    /// <param name="subgroups">The values of every subgroup, in time order.</param>
    /// <param name="lower">The lower specification limit.</param>
    /// <param name="upper">The upper specification limit.</param>
    /// <returns>The chart.</returns>
    public static XbarRChart Analyse(IReadOnlyList<(Guid Key, IReadOnlyList<decimal> Values)> subgroups, decimal? lower, decimal? upper)
    {
        ArgumentNullException.ThrowIfNull(subgroups);
        var filled = subgroups.Where(g => g.Values.Count > 0).ToList();
        var all = filled.SelectMany(g => g.Values).ToList();
        decimal? mean = all.Count > 0 ? all.Average() : null;
        var sigma = Deviation(all);

        decimal? center = null;
        decimal? range = null;
        decimal? ucl = null;
        decimal? lcl = null;
        decimal? rangeUcl = null;
        decimal? rangeLcl = null;
        if (filled.Count > 0)
        {
            center = filled.Average(g => g.Values.Average());
            range = filled.Average(g => g.Values.Max() - g.Values.Min());
            var size = (int)Math.Round((decimal)all.Count / filled.Count, MidpointRounding.AwayFromZero);
            if (size >= 2)
            {
                var (a2, d3, d4) = Constants[Math.Min(10, size) - 2];
                ucl = center + (a2 * range);
                lcl = center - (a2 * range);
                rangeUcl = d4 * range;
                rangeLcl = d3 * range;
            }
        }

        var points = filled.ConvertAll(g =>
        {
            var average = g.Values.Average();
            return new XbarRPoint(
                g.Key,
                g.Values.Count,
                Math.Round(average, Decimals, MidpointRounding.AwayFromZero),
                Math.Round(g.Values.Max() - g.Values.Min(), Decimals, MidpointRounding.AwayFromZero),
                average > ucl || average < lcl,
                average < lower || average > upper);
        }).ToList();

        decimal? cp = null;
        decimal? cpk = null;
        if (sigma > 0m)
        {
            cp = (upper - lower) / (6m * sigma);
            var above = (upper - mean) / (3m * sigma);
            var below = (mean - lower) / (3m * sigma);
            cpk = above is null || below is null ? above ?? below : Math.Min(above.Value, below.Value);
        }

        var outside = all.Count(v => v < lower || v > upper);
        return new XbarRChart(
            points,
            Round(center, Decimals),
            Round(ucl, Decimals),
            Round(lcl, Decimals),
            Round(range, Decimals),
            Round(rangeUcl, Decimals),
            Round(rangeLcl, Decimals),
            Round(sigma, Decimals),
            Round(mean, Decimals),
            Round(cp, 3),
            Round(cpk, 3),
            all.Count == 0 ? 0m : Math.Round(100m * outside / all.Count, 2, MidpointRounding.AwayFromZero),
            all.Count,
            points.Count);
    }

    private static decimal? Round(decimal? value, int decimals) =>
        value is { } number ? Math.Round(number, decimals, MidpointRounding.AwayFromZero) : null;

    private static decimal? Deviation(List<decimal> values)
    {
        if (values.Count < 2)
        {
            return null;
        }

        var mean = values.Average();
        var variance = values.Sum(v => (v - mean) * (v - mean)) / (values.Count - 1);
        return (decimal)Math.Sqrt((double)variance);
    }
}
