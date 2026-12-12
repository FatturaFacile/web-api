// <copyright file="LandedCostSplitter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.LandedCosts;

/// <summary>
/// Splits an amount over weights with the largest remainder method (the legacy "Decimal::allocate"): the shares are whole cents and add up
/// to the amount exactly.
/// </summary>
public static class LandedCostSplitter
{
    private const decimal Cent = 0.01m;

    /// <summary>
    /// Splits an amount.
    /// </summary>
    /// <param name="amount">The amount (two decimals).</param>
    /// <param name="weights">The weights, all greater than zero.</param>
    /// <returns>The shares in the order of the weights.</returns>
    public static IReadOnlyList<decimal> Allocate(decimal amount, IReadOnlyList<decimal> weights)
    {
        ArgumentNullException.ThrowIfNull(weights);
        var sum = weights.Sum();
        var exact = weights.Select(w => amount * w / sum).ToList();
        var shares = exact.ConvertAll(e => Math.Floor(e / Cent) * Cent);
        var cents = (int)Math.Round((amount - shares.Sum()) / Cent, MidpointRounding.AwayFromZero);
        foreach (var index in Enumerable.Range(0, shares.Count).OrderByDescending(i => exact[i] - shares[i]).ThenBy(i => i).Take(Math.Max(0, cents)))
        {
            shares[index] += Cent;
        }

        return shares;
    }
}
