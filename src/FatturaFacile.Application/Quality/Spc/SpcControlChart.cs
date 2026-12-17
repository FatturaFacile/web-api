// <copyright file="SpcControlChart.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Runtime.InteropServices;

namespace FatturaFacile.Application.Quality.Spc;

/// <summary>
/// X-bar/R control charts, process capability (Cp and Cpk from the within subgroup sigma, Pp and Ppk from the overall sigma)
/// and the Nelson rules. On the X-bar chart the point that completes a pattern is reported: 1 beyond 3 sigma, 2 nine on one
/// side of the center, 3 six steadily increasing or decreasing, 4 fourteen alternating, 5 two of three beyond 2 sigma,
/// 6 four of five beyond 1 sigma. The range chart uses rule 1 only.
/// </summary>
public static class SpcControlChart
{
    /// <summary>The number of subgroups from which limits and indices are reliable.</summary>
    public const int ReliableSubgroups = 20;

    private const int MinSize = 2;

    /// <summary>Shewhart constant A2 for subgroup sizes 2 to 10.</summary>
    private static readonly double[] A2 = [1.880, 1.023, 0.729, 0.577, 0.483, 0.419, 0.373, 0.337, 0.308];

    private static readonly double[] D3 = [0, 0, 0, 0, 0, 0.076, 0.136, 0.184, 0.223];

    private static readonly double[] D4 = [3.267, 2.574, 2.282, 2.114, 2.004, 1.924, 1.864, 1.816, 1.777];

    private static readonly double[] D2 = [1.128, 1.693, 2.059, 2.326, 2.534, 2.704, 2.847, 2.970, 3.078];

    /// <summary>Builds the chart of subgroups ordered oldest first.</summary>
    /// <param name="characteristicId">The characteristic.</param>
    /// <param name="subgroupSize">The subgroup size.</param>
    /// <param name="lowerLimit">The lower specification limit.</param>
    /// <param name="upperLimit">The upper specification limit.</param>
    /// <param name="subgroups">The subgroups.</param>
    /// <returns>The chart.</returns>
    public static SpcChartDto Build(Guid characteristicId, int subgroupSize, decimal? lowerLimit, decimal? upperLimit, IReadOnlyList<SpcSubgroup> subgroups)
    {
        ArgumentNullException.ThrowIfNull(subgroups);
        var chart = new SpcChartDto
        {
            CharacteristicId = characteristicId,
            SubgroupSize = subgroupSize,
            SubgroupCount = subgroups.Count,
            IsReliable = subgroups.Count >= ReliableSubgroups,
            Points = [.. subgroups.Select(s => new SpcPointDto { SampleId = s.SampleId, SampledAt = s.SampledAt, Lot = s.Lot, Mean = s.Mean, Range = s.Range })],
            InControl = true,
        };
        var constant = subgroupSize - MinSize;
        if (subgroups.Count < 2 || constant < 0 || constant >= A2.Length)
        {
            return chart;
        }

        var grandMean = subgroups.Average(s => (double)s.Mean);
        var meanRange = subgroups.Average(s => (double)s.Range);
        var means = new Limits(grandMean, grandMean + (A2[constant] * meanRange), grandMean - (A2[constant] * meanRange));
        var ranges = new Limits(meanRange, D4[constant] * meanRange, D3[constant] * meanRange);
        var violations = Violations(subgroups, means, ranges);
        double[] values = [.. subgroups.SelectMany(s => s.Measurements).Select(v => (double)v)];

        return chart with
        {
            Limits = new SpcLimitsDto { Xbar = Describe(means), Range = Describe(ranges) },
            Capability = Capability(lowerLimit, upperLimit, grandMean, meanRange / D2[constant], values),
            Violations = violations,
            InControl = violations.Count == 0,
        };
    }

    private static decimal Round(double value, int digits) => Math.Round((decimal)value, digits, MidpointRounding.AwayFromZero);

    private static SpcLimitSetDto Describe(Limits limits) =>
        new() { Center = Round(limits.Center, 5), Ucl = Round(limits.Upper, 5), Lcl = Round(limits.Lower, 5) };

    private static SpcCapabilityDto Capability(decimal? lower, decimal? upper, double mean, double sigmaWithin, double[] values)
    {
        var overallMean = values.Length == 0 ? mean : values.Average();
        var sigmaOverall = values.Length > 1 ? Math.Sqrt(values.Sum(v => (v - overallMean) * (v - overallMean)) / (values.Length - 1)) : 0d;
        var (cp, cpk) = Indices((double?)lower, (double?)upper, sigmaWithin, mean);
        var (pp, ppk) = Indices((double?)lower, (double?)upper, sigmaOverall, overallMean);
        return new SpcCapabilityDto
        {
            Mean = Round(mean, 5),
            SigmaWithin = Round(sigmaWithin, 6),
            SigmaOverall = Round(sigmaOverall, 6),
            Cp = cp,
            Cpk = cpk,
            Pp = pp,
            Ppk = ppk,
            MeasurementCount = values.Length,
        };
    }

    private static (decimal? Spread, decimal? Centering) Indices(double? lower, double? upper, double sigma, double center)
    {
        if (sigma <= 0d)
        {
            return (null, null);
        }

        var spread = (upper - lower) / (6 * sigma);
        var above = (upper - center) / (3 * sigma);
        var below = (center - lower) / (3 * sigma);
        var centering = above is { } a && below is { } b ? Math.Min(a, b) : above ?? below;
        return (spread is { } s ? Round(s, 3) : null, centering is { } c ? Round(c, 3) : null);
    }

    private static List<SpcViolationDto> Violations(IReadOnlyList<SpcSubgroup> subgroups, Limits means, Limits ranges)
    {
        var found = new List<SpcViolationDto>();
        void Flag(int index, string chart, int rule) =>
            found.Add(new SpcViolationDto { SampleId = subgroups[index].SampleId, Index = index, Chart = chart, Rule = rule });

        for (var i = 0; i < subgroups.Count; i++)
        {
            var range = (double)subgroups[i].Range;
            if (range > ranges.Upper || (ranges.Lower > 0 && range < ranges.Lower))
            {
                Flag(i, "range", 1);
            }
        }

        var sigma = (means.Upper - means.Center) / 3;
        if (sigma > 0d)
        {
            double[] z = [.. subgroups.Select(s => ((double)s.Mean - means.Center) / sigma)];
            for (var i = 0; i < z.Length; i++)
            {
                foreach (var rule in Rules(z, i))
                {
                    Flag(i, "xbar", rule);
                }
            }
        }

        return [.. found.OrderBy(v => v.Index).ThenBy(v => v.Chart, StringComparer.Ordinal).ThenBy(v => v.Rule)];
    }

    private static IEnumerable<int> Rules(double[] z, int i)
    {
        if (Math.Abs(z[i]) > 3)
        {
            yield return 1;
        }

        if (i >= 8 && (z[(i - 8)..(i + 1)].All(v => v > 0) || z[(i - 8)..(i + 1)].All(v => v < 0)))
        {
            yield return 2;
        }

        if (i >= 5 && Monotonic(z[(i - 5)..(i + 1)]))
        {
            yield return 3;
        }

        if (i >= 13 && Alternating(z[(i - 13)..(i + 1)]))
        {
            yield return 4;
        }

        if (Zone(z, i, 3, 2, 2))
        {
            yield return 5;
        }

        if (Zone(z, i, 5, 4, 1))
        {
            yield return 6;
        }
    }

    /// <summary>Tells whether the point is beyond the zone and at least "needed" of the last "window" points are, on the same side.</summary>
    /// <param name="z">The standardized means.</param>
    /// <param name="i">The point.</param>
    /// <param name="window">The points looked at.</param>
    /// <param name="needed">The points required.</param>
    /// <param name="sigmas">The zone.</param>
    /// <returns>Whether the rule is triggered.</returns>
    private static bool Zone(double[] z, int i, int window, int needed, double sigmas)
    {
        double side = z[i] < 0 ? -1 : 1;
        return side * z[i] > sigmas && z[Math.Max(0, i - window + 1)..(i + 1)].Where(v => side * v > sigmas).Take(needed).Count() >= needed;
    }

    private static bool Monotonic(double[] values)
    {
        var pairs = values.Zip(values.Skip(1)).ToList();
        return pairs.TrueForAll(p => p.Second > p.First) || pairs.TrueForAll(p => p.Second < p.First);
    }

    private static bool Alternating(double[] values) =>
        Enumerable.Range(2, values.Length - 2).All(i => (values[i - 1] - values[i - 2]) * (values[i] - values[i - 1]) < 0);

    [StructLayout(LayoutKind.Auto)]
    private readonly record struct Limits(double Center, double Upper, double Lower);
}
