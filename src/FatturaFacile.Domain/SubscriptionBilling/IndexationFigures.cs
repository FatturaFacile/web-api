// <copyright file="IndexationFigures.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.SubscriptionBilling;

/// <summary>
/// The figures of an indexation: the indices compared, the percentages and the recurring amount of one period before and after.
/// </summary>
/// <param name="BaseIndex">The index of the base month.</param>
/// <param name="NewIndex">The latest index published.</param>
/// <param name="VariationPercent">The variation of the index, in percent.</param>
/// <param name="AppliedPercent">The percentage applied to the price.</param>
/// <param name="OldRecurringAmount">The recurring amount of one period before.</param>
/// <param name="NewRecurringAmount">The recurring amount of one period after.</param>
public sealed record IndexationFigures(
    decimal BaseIndex,
    decimal NewIndex,
    decimal VariationPercent,
    decimal AppliedPercent,
    decimal OldRecurringAmount,
    decimal NewRecurringAmount)
{
    /// <summary>The lowest percentage applied: an index that falls never lowers the price.</summary>
    public const decimal NoDecrease = 0m;

    /// <summary>
    /// Computes the percentage applied: the variation times the contractual ratio, never below zero (no decrease) and capped at the
    /// contractual maximum.
    /// </summary>
    /// <param name="baseIndex">The index of the base month.</param>
    /// <param name="newIndex">The latest index published.</param>
    /// <param name="ratioPercent">The share of the variation applied, in percent.</param>
    /// <param name="capPercent">The maximum increase, in percent, or <see langword="null"/>.</param>
    /// <returns>The variation, the percentage applied and whether the cap applied.</returns>
    public static (decimal Variation, decimal Applied, bool Capped) Percentages(decimal baseIndex, decimal newIndex, decimal ratioPercent, decimal? capPercent)
    {
        var variation = (SubscriptionMoney.Divide(newIndex, baseIndex) - 1m) * 100m;
        var applied = Math.Max(NoDecrease, SubscriptionMoney.Divide(variation * ratioPercent, 100m));
        var capped = false;
        if (capPercent is { } cap && applied > cap)
        {
            applied = cap;
            capped = true;
        }

        return (variation, SubscriptionMoney.Round4(applied), capped);
    }
}
