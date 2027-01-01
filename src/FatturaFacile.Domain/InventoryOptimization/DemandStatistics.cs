// <copyright file="DemandStatistics.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.InventoryOptimization;

/// <summary>The demand statistics.</summary>
public static class DemandStatistics
{
    /// <summary>Runs the profile operation.</summary>
    /// <param name="nonZeroValues">The non zero values.</param>
    /// <param name="periods">The periods.</param>
    /// <returns>The result.</returns>
    public static DemandProfile Profile(IEnumerable<double> nonZeroValues, int periods)
    {
        ArgumentNullException.ThrowIfNull(nonZeroValues);
        if (periods <= 0)
        {
            return new DemandProfile(0, 0, 0, 1, 0, 0);
        }

        var values = nonZeroValues.Where(v => v > 0).ToArray();
        var nonZero = Math.Min(values.Length, periods);
        var mean = values.Sum() / periods;
        var variance = periods > 1 ? Math.Max(0, (values.Sum(v => v * v) - (periods * mean * mean)) / (periods - 1)) : 0;
        var deviation = Math.Sqrt(variance);
        return new DemandProfile(mean, deviation, mean > 0 ? deviation / mean : 0, (periods - nonZero) / (double)periods, periods, nonZero);
    }
}
