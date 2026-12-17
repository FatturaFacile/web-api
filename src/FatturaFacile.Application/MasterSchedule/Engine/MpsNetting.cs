// <copyright file="MpsNetting.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.MasterSchedule;

namespace FatturaFacile.Application.MasterSchedule.Engine;

/// <summary>Nets the forecast against the confirmed orders.</summary>
public static class MpsNetting
{
    /// <summary>Computes the consumed forecast and the net demand per bucket.</summary>
    /// <param name="forecast">The forecast per bucket.</param>
    /// <param name="firm">The orders per bucket, as many as the forecast.</param>
    /// <param name="rule">The consumption rule.</param>
    /// <param name="backward">The backward window.</param>
    /// <param name="forward">The forward window.</param>
    /// <returns>Consumed forecast and net demand per bucket.</returns>
    public static IReadOnlyList<(decimal Consumed, decimal Net)> Net(IReadOnlyList<decimal> forecast, IReadOnlyList<decimal> firm, string rule, int backward, int forward)
    {
        ArgumentNullException.ThrowIfNull(forecast);
        ArgumentNullException.ThrowIfNull(firm);
        var plan = forecast.Select(v => Math.Max(0m, v)).ToArray();
        var orders = firm.Select(v => Math.Max(0m, v)).ToArray();
        if (string.Equals(rule, MpsVocabulary.ForecastPlusActual, StringComparison.Ordinal))
        {
            return [.. plan.Select((v, i) => (0m, v + orders[i]))];
        }

        if (!string.Equals(rule, MpsVocabulary.BackwardForward, StringComparison.Ordinal))
        {
            return [.. plan.Select((v, i) => (Math.Min(v, orders[i]), Math.Max(v, orders[i])))];
        }

        var left = (decimal[])plan.Clone();
        for (var index = 0; index < plan.Length; index++)
        {
            var toConsume = orders[index];

            // Own bucket first, then the nearest earlier ones, then the later ones.
            var targets = Enumerable.Range(0, backward + 1).Select(step => index - step)
                .Concat(Enumerable.Range(1, forward).Select(step => index + step))
                .Where(t => t >= 0 && t < plan.Length);
            foreach (var target in targets)
            {
                var take = Math.Min(toConsume, left[target]);
                left[target] -= take;
                toConsume -= take;
            }
        }

        return [.. plan.Select((v, i) => (v - left[i], left[i] + orders[i]))];
    }
}
