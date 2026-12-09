// <copyright file="TieredRateCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.AgentCommissions;

/// <summary>
/// Progressive (marginal) commission over the cumulative turnover of a rule: the part of a new base that falls inside a
/// tier earns the rate of that tier, like income-tax brackets. A base that crosses a threshold is split.
/// </summary>
public static class TieredRateCalculator
{
    private const int CentsScale = 2;
    private const int RateScale = 4;

    /// <summary>Calculates the commission of a base on top of the turnover already reached.</summary>
    /// <param name="baseAmount">The net amount.</param>
    /// <param name="cumulativeBefore">The turnover before the base.</param>
    /// <param name="tiers">The tiers ordered by their start.</param>
    /// <returns>The commission and its effective rate.</returns>
    public static TieredCommission Calculate(decimal baseAmount, decimal cumulativeBefore, IReadOnlyList<CommissionTierBand> tiers)
    {
        ArgumentNullException.ThrowIfNull(tiers);
        if (baseAmount == 0m || tiers.Count == 0)
        {
            return new TieredCommission(0m, EffectiveRate: null);
        }

        var positiveBase = Math.Max(baseAmount, 0m);
        var start = Math.Max(cumulativeBefore, 0m);
        var end = start + positiveBase;
        var commission = 0m;
        foreach (var tier in tiers)
        {
            var low = Math.Max(tier.From, start);
            var high = tier.To is { } to ? Math.Min(to, end) : end;
            if (high <= low)
            {
                continue;
            }

            commission += (high - low) * tier.Rate / 100m;
        }

        var rounded = Math.Round(commission, CentsScale, MidpointRounding.AwayFromZero);
        decimal? effective = positiveBase > 0m
            ? Math.Round(rounded * 100m / positiveBase, RateScale, MidpointRounding.AwayFromZero)
            : null;
        return new TieredCommission(rounded, effective);
    }

    /// <summary>
    /// Tells whether a tier table starts at zero and is contiguous, so that no part of the turnover is left without a rate.
    /// </summary>
    /// <param name="tiers">The tiers ordered by their start.</param>
    /// <returns><see langword="true"/> when the table is valid.</returns>
    public static bool IsContiguous(IReadOnlyList<CommissionTierBand> tiers)
    {
        ArgumentNullException.ThrowIfNull(tiers);
        if (tiers.Count == 0 || tiers[0].From != 0m)
        {
            return false;
        }

        var last = tiers.Count - 1;
        for (var index = 0; index < tiers.Count; index++)
        {
            var tier = tiers[index];
            if (tier.To is not { } to)
            {
                if (index != last)
                {
                    return false;
                }

                continue;
            }

            if (to <= tier.From || (index < last && tiers[index + 1].From != to))
            {
                return false;
            }
        }

        return true;
    }
}
