// <copyright file="CrostonForecaster.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.InventoryOptimization;

/// <summary>The croston forecaster.</summary>
public static class CrostonForecaster
{
    /// <summary>Runs the rate operation.</summary>
    /// <param name="series">The series.</param>
    /// <param name="alpha">The alpha.</param>
    /// <returns>The result.</returns>
    public static double Rate(IReadOnlyList<double> series, double alpha)
    {
        ArgumentNullException.ThrowIfNull(series);
        double? size = null;
        double? interval = null;
        var sinceLast = 1;
        foreach (var demand in series)
        {
            if (demand <= 0)
            {
                sinceLast++;
                continue;
            }

            size = size is null ? demand : (alpha * demand) + ((1 - alpha) * size.Value);
            interval = interval is null ? sinceLast : (alpha * sinceLast) + ((1 - alpha) * interval.Value);
            sinceLast = 1;
        }

        return size is null || interval is not > 0 ? 0 : size.Value / interval.Value;
    }
}
