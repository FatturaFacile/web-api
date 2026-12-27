// <copyright file="LatencyHistogram.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Observability;

/// <summary>A fixed histogram of request durations, with the same interpolation as the Prometheus "histogram_quantile".</summary>
public static class LatencyHistogram
{
    /// <summary>Gets the upper bounds of the buckets in milliseconds; one more bucket holds the slower requests.</summary>
    public static IReadOnlyList<double> Bounds { get; } = [5, 10, 25, 50, 100, 250, 500, 1000, 2500, 5000, 10000];

    /// <summary>The bucket of a duration.</summary>
    /// <param name="durationMs">The duration.</param>
    /// <returns>The index, from 0 to the number of bounds.</returns>
    public static int IndexOf(double durationMs)
    {
        var index = 0;
        while (index < Bounds.Count && durationMs > Bounds[index])
        {
            index++;
        }

        return index;
    }

    /// <summary>Estimates a quantile.</summary>
    /// <param name="counts">The requests per bucket.</param>
    /// <param name="rankShare">The quantile, from 0 to 1.</param>
    /// <returns>Milliseconds, or <see langword="null"/> without requests; slower than the last bound gives that bound.</returns>
    public static double? Quantile(IReadOnlyList<long> counts, double rankShare)
    {
        ArgumentNullException.ThrowIfNull(counts);
        var total = counts.Sum();
        if (total <= 0)
        {
            return null;
        }

        var rank = Math.Clamp(rankShare, 0, 1) * total;
        double below = 0;
        double previousBound = 0;
        for (var i = 0; i < Bounds.Count && i < counts.Count; i++)
        {
            var cumulative = below + counts[i];
            if (cumulative >= rank && counts[i] > 0)
            {
                return Math.Round(previousBound + ((Bounds[i] - previousBound) * ((rank - below) / counts[i])), 2, MidpointRounding.ToEven);
            }

            below = cumulative;
            previousBound = Bounds[i];
        }

        return previousBound;
    }

    /// <summary>The share of requests in the buckets up to the first bound that covers a target.</summary>
    /// <param name="counts">The requests per bucket.</param>
    /// <param name="targetMs">The target.</param>
    /// <returns>Percent, or <see langword="null"/> without requests.</returns>
    public static double? PercentWithin(IReadOnlyList<long> counts, double targetMs)
    {
        ArgumentNullException.ThrowIfNull(counts);
        var total = counts.Sum();
        if (total <= 0)
        {
            return null;
        }

        var last = IndexOf(targetMs);
        var within = last >= Bounds.Count ? total : counts.Take(last + 1).Sum();
        return within * 100d / total;
    }
}
