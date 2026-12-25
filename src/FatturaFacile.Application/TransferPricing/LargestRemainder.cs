// <copyright file="LargestRemainder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Splits an amount over weights so that the parts add up to it to the cent.</summary>
public static class LargestRemainder
{
    /// <summary>Splits an amount; the cents left go to the largest remainders, ties in the order of the weights.</summary>
    /// <param name="amount">The amount, with two decimals.</param>
    /// <param name="weights">The weights.</param>
    /// <returns>One part per weight.</returns>
    public static IReadOnlyList<decimal> Split(decimal amount, IReadOnlyList<decimal> weights)
    {
        ArgumentNullException.ThrowIfNull(weights);
        var sum = weights.Sum(w => Math.Max(0m, w));
        if (sum <= 0m)
        {
            return [.. weights.Select(_ => 0m)];
        }

        var cents = Math.Abs(Math.Round(amount * 100m, MidpointRounding.AwayFromZero));
        var exact = weights.Select(w => cents * Math.Max(0m, w) / sum).ToArray();
        var parts = exact.Select(Math.Floor).ToArray();
        var left = (int)(cents - parts.Sum());
        foreach (var index in Enumerable.Range(0, parts.Length).OrderByDescending(i => exact[i] - parts[i]).ThenBy(i => i).Take(left))
        {
            parts[index]++;
        }

        var sign = amount < 0m ? -1m : 1m;
        return [.. parts.Select(p => sign * p / 100m)];
    }
}
