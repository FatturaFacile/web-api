// <copyright file="AllocationSpread.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Controlling.Common;

namespace FatturaFacile.Application.Controlling.Allocations;

/// <summary>Splits an amount in proportion to weights without losing a fraction.</summary>
public static class AllocationSpread
{
    /// <summary>
    /// Splits the total: every share is rounded to four decimals and the residual goes to the line with the largest weight (the
    /// first one on a tie), so that the shares add up to the total exactly.
    /// </summary>
    /// <param name="total">The amount.</param>
    /// <param name="weights">The non-negative weights.</param>
    /// <returns>The shares, in the order of the weights (all zero when every weight is zero).</returns>
    public static IReadOnlyList<decimal> Spread(decimal total, IReadOnlyList<decimal> weights)
    {
        ArgumentNullException.ThrowIfNull(weights);
        var shares = new decimal[weights.Count];
        var sum = weights.Sum();
        if (sum <= 0m)
        {
            return shares;
        }

        var largest = 0;
        var assigned = 0m;
        for (var index = 0; index < weights.Count; index++)
        {
            shares[index] = ControllingMath.Amount(total * weights[index] / sum);
            assigned += shares[index];
            if (weights[index] > weights[largest])
            {
                largest = index;
            }
        }

        shares[largest] += total - assigned;
        return shares;
    }
}
