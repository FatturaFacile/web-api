// <copyright file="ValueAtRisk.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.FxRisk;

/// <summary>The one day value at risk of an exposure (Laravel "ForeignExchangeRiskService").</summary>
public static class ValueAtRisk
{
    /// <summary>The rates the volatility needs.</summary>
    public const int MinimumRates = 10;

    private const double Z95 = 1.64485;

    /// <summary>Computes the value at risk at 95%.</summary>
    /// <param name="exposure">The exposure.</param>
    /// <param name="rates">The published rates, newest first.</param>
    /// <returns>The amount, or <see langword="null"/> when the history is too short.</returns>
    public static decimal? At95(decimal exposure, IReadOnlyList<decimal> rates)
    {
        ArgumentNullException.ThrowIfNull(rates);
        if (rates.Count < MinimumRates)
        {
            return null;
        }

        var changes = Enumerable.Range(0, rates.Count - 1).Select(i => (double)((rates[i] - rates[i + 1]) / rates[i + 1])).ToList();
        var mean = changes.Average();
        var deviation = Math.Sqrt(changes.Sum(c => (c - mean) * (c - mean)) / (changes.Count - 1));
        return Math.Round(Math.Abs(exposure) * (decimal)(deviation * Z95), 2, MidpointRounding.AwayFromZero);
    }
}
