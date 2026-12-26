// <copyright file="AccuracyMetrics.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Forecasting;

/// <summary>The forecast errors in percent: MAPE over the periods with sales, WAPE weighted by the sales.</summary>
public record AccuracyMetrics
{
    /// <summary>Gets the mean absolute percentage error.</summary>
    public decimal Mape { get; init; }

    /// <summary>Gets the weighted absolute percentage error.</summary>
    public decimal Wape { get; init; }

    /// <summary>Gets the number of periods compared.</summary>
    public int SampleSize { get; init; }

    /// <summary>Computes the metrics of pairs of actual and forecast quantities.</summary>
    /// <param name="pairs">The pairs.</param>
    /// <returns>The metrics, rounded to two decimals.</returns>
    public static AccuracyMetrics From(IReadOnlyCollection<(decimal Actual, decimal Forecast)> pairs)
    {
        ArgumentNullException.ThrowIfNull(pairs);
        var total = pairs.Sum(p => Math.Abs(p.Actual));
        var percentages = pairs.Where(p => p.Actual > 0m).Select(p => Math.Abs(p.Actual - p.Forecast) / p.Actual).ToList();
        return new AccuracyMetrics
        {
            Mape = percentages.Count == 0 ? 0m : Math.Round(percentages.Average() * 100m, 2, MidpointRounding.AwayFromZero),
            Wape = total > 0m ? Math.Round(pairs.Sum(p => Math.Abs(p.Actual - p.Forecast)) / total * 100m, 2, MidpointRounding.AwayFromZero) : 0m,
            SampleSize = pairs.Count,
        };
    }
}
