// <copyright file="CustomsFreightAllocation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Customs.Quotes;

namespace FatturaFacile.Application.Customs.Consolidations;

/// <summary>Shares a freight cost by weight; the last share takes what rounding leaves.</summary>
public static class CustomsFreightAllocation
{
    /// <summary>Shares the freight.</summary>
    /// <param name="freight">The freight.</param>
    /// <param name="weights">The weights, in the order of the shares; their total is above zero.</param>
    /// <returns>The shares, adding up to the freight.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The weights do not add up to more than zero.</exception>
    public static IReadOnlyList<decimal> Split(decimal freight, IReadOnlyList<decimal> weights)
    {
        ArgumentNullException.ThrowIfNull(weights);
        var total = weights.Sum();
        if (total <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(weights), "The weights must add up to more than zero.");
        }

        var remaining = freight;
        var shares = new List<decimal>(weights.Count);
        for (var index = 0; index < weights.Count; index++)
        {
            var share = index == weights.Count - 1
                ? remaining
                : Math.Min(CustomsFreightPricing.Round(freight * weights[index] / total), remaining);
            remaining -= share;
            shares.Add(share);
        }

        return shares;
    }
}
