// <copyright file="PaymentDelayStatistics.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Forecasting;

/// <summary>
/// Exponentially weighted statistics of the payment delays: an invoice settled "age" days ago weighs 0.5 ^ (age / half-life), so the
/// recent months drive the estimate.
/// </summary>
public static class PaymentDelayStatistics
{
    /// <summary>The days after the due date still counted as on time.</summary>
    public const int OnTimeToleranceDays = 1;

    /// <summary>Computes the statistics.</summary>
    /// <param name="samples">The settled invoices.</param>
    /// <param name="halfLifeDays">The half-life of the weights.</param>
    /// <returns>The statistics; a customer without history is on time.</returns>
    public static DelayStatistics Compute(IReadOnlyList<DelaySample> samples, int halfLifeDays)
    {
        ArgumentNullException.ThrowIfNull(samples);
        ArgumentOutOfRangeException.ThrowIfLessThan(halfLifeDays, 1);
        if (samples.Count == 0)
        {
            return new DelayStatistics(0d, 0d, 1d, 0);
        }

        var weights = samples.Select(s => Math.Pow(0.5, (double)Math.Max(0, s.AgeDays) / halfLifeDays)).ToArray();
        var total = weights.Sum();
        var mean = samples.Select((s, i) => weights[i] * s.DaysLate).Sum() / total;
        var variance = samples.Select((s, i) => weights[i] * Math.Pow(s.DaysLate - mean, 2)).Sum() / total;
        var onTime = samples.Select((s, i) => s.DaysLate <= OnTimeToleranceDays ? weights[i] : 0d).Sum() / total;
        return new DelayStatistics(mean, Math.Sqrt(variance), onTime, samples.Count);
    }
}
