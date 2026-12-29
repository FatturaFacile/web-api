// <copyright file="ProportionalShare.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.BondedWarehouses;

/// <summary>
/// Apportions an amount of a lot to the quantity discharged. The share is the difference of two cumulative figures, so the
/// shares of the successive discharges always add up to the initial amount.
/// </summary>
public static class ProportionalShare
{
    /// <summary>The share of an amount.</summary>
    /// <param name="initialAmount">The amount of the whole lot.</param>
    /// <param name="initialQuantity">The quantity of the whole lot.</param>
    /// <param name="remainingBefore">The quantity left before the discharge.</param>
    /// <param name="quantity">The quantity discharged.</param>
    /// <param name="scale">The decimals of the amount.</param>
    /// <returns>The share.</returns>
    public static decimal Of(decimal initialAmount, decimal initialQuantity, decimal remainingBefore, decimal quantity, int scale = 2)
    {
        if (initialQuantity <= 0m || quantity <= 0m)
        {
            return 0m;
        }

        var remainingAfter = Math.Max(0m, remainingBefore - quantity);
        var before = Round(initialAmount * (initialQuantity - remainingBefore) / initialQuantity, scale);
        var after = remainingAfter == 0m
            ? Round(initialAmount, scale)
            : Round(initialAmount * (initialQuantity - remainingAfter) / initialQuantity, scale);
        return Math.Max(0m, after - before);
    }

    private static decimal Round(decimal value, int scale) => Math.Round(value, scale, MidpointRounding.AwayFromZero);
}
