// <copyright file="HoltWinters.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Forecasting;

/// <summary>
/// Multiplicative Holt-Winters with a grid search of the smoothing constants, compared with a mean model: the lower one-step error
/// wins, so a flat noisy series is not forced into a seasonal shape. The seasonal model needs two full positive seasons.
/// </summary>
public static class HoltWinters
{
    /// <summary>The name of the seasonal model.</summary>
    public const string Seasonal = "holt_winters";

    /// <summary>The name of the mean model.</summary>
    public const string Mean = "mean";

    private static readonly double[] Alphas = [0.1, 0.2, 0.3, 0.5, 0.7];
    private static readonly double[] Betas = [0.0, 0.05, 0.1, 0.2];
    private static readonly double[] Gammas = [0.0, 0.1, 0.3, 0.5];

    /// <summary>Forecasts a series.</summary>
    /// <param name="series">The observations, oldest first.</param>
    /// <param name="seasonLength">The observations of a season.</param>
    /// <param name="periodsAhead">The periods to forecast.</param>
    /// <returns>The forecast.</returns>
    /// <exception cref="ArgumentOutOfRangeException">An argument is out of range.</exception>
    public static DemandModelResult Forecast(IReadOnlyList<double> series, int seasonLength, int periodsAhead)
    {
        ArgumentNullException.ThrowIfNull(series);
        if (series.Count == 0)
        {
            throw new ArgumentOutOfRangeException(nameof(series), "The series is empty.");
        }

        ArgumentOutOfRangeException.ThrowIfLessThan(seasonLength, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(periodsAhead, 1);
        var mean = MeanModel(series, periodsAhead);
        if (series.Count < 2 * seasonLength || seasonLength < 2 || series.Min() <= 0d)
        {
            return mean;
        }

        var best = (Sse: double.MaxValue, Count: 1, Predictions: Array.Empty<double>(), Seasonality: 1d);
        foreach (var alpha in Alphas)
        {
            foreach (var beta in Betas)
            {
                foreach (var gamma in Gammas)
                {
                    var fit = Fit(series, seasonLength, (alpha, beta, gamma), periodsAhead);
                    if (fit.Sse < best.Sse)
                    {
                        best = fit;
                    }
                }
            }
        }

        // Both models are scored on the same one-step forecasts (the periods after the first season).
        var seasonalError = best.Sse / best.Count;
        return seasonalError >= MeanOneStepError(series, seasonLength)
            ? mean
            : new DemandModelResult(best.Predictions, Math.Sqrt(seasonalError), best.Seasonality, Seasonal);
    }

    private static DemandModelResult MeanModel(IReadOnlyList<double> series, int periodsAhead)
    {
        var mean = series.Average();
        var variance = series.Count > 1 ? series.Sum(v => Math.Pow(v - mean, 2)) / (series.Count - 1) : 0d;
        return new DemandModelResult([.. Enumerable.Repeat(Math.Max(0d, mean), periodsAhead)], Math.Sqrt(variance), 1d, Mean);
    }

    private static double MeanOneStepError(IReadOnlyList<double> series, int from)
    {
        var sum = series.Take(from).Sum();
        var errors = 0d;
        for (var t = from; t < series.Count; t++)
        {
            errors += Math.Pow(series[t] - (sum / t), 2);
            sum += series[t];
        }

        return errors / (series.Count - from);
    }

    private static (double Sse, int Count, double[] Predictions, double Seasonality) Fit(
        IReadOnlyList<double> series,
        int season,
        (double Alpha, double Beta, double Gamma) smoothing,
        int periodsAhead)
    {
        var firstMean = series.Take(season).Average();
        var level = firstMean;
        var trend = (series.Skip(season).Take(season).Average() - firstMean) / season;

        // The seasonal factors start from the first season only, so the one-step errors of the later periods are honest.
        var seasonal = series.Take(season).Select(v => v / firstMean).ToArray();
        var sse = 0d;
        var errors = 0;
        for (var t = season; t < series.Count; t++)
        {
            var index = t % season;
            sse += Math.Pow(series[t] - ((level + trend) * seasonal[index]), 2);
            errors++;
            var previous = level;
            level = (smoothing.Alpha * (series[t] / seasonal[index])) + ((1d - smoothing.Alpha) * (level + trend));
            trend = (smoothing.Beta * (level - previous)) + ((1d - smoothing.Beta) * trend);
            seasonal[index] = (smoothing.Gamma * (series[t] / level)) + ((1d - smoothing.Gamma) * seasonal[index]);
        }

        var predictions = Enumerable.Range(1, periodsAhead)
            .Select(h => Math.Max(0d, (level + (h * trend)) * seasonal[(series.Count + h - 1) % season]))
            .ToArray();
        return (sse, Math.Max(1, errors), predictions, seasonal[series.Count % season]);
    }
}
