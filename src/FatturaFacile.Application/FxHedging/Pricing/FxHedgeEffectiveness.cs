// <copyright file="FxHedgeEffectiveness.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.FxHedging.Common;
using FatturaFacile.Domain.FxHedging;

namespace FatturaFacile.Application.FxHedging.Pricing;

/// <summary>
/// Splits the cumulative fair value of a derivative into its effective and ineffective portion with the "lesser of" rule against the hypothetical
/// derivative (the perfect hedge of the hedged item), as Laravel "HedgeEffectivenessCalculator": the effective portion is the smaller of the two
/// absolute changes, with the sign of both, and zero when they move in opposite directions. A speculative derivative has no effective portion.
/// The dollar-offset ratio is returned as documentation of the 80 to 125 percent corridor.
/// </summary>
public static class FxHedgeEffectiveness
{
    private const decimal Percent = 100m;
    private const int RatioDecimals = 2;

    /// <summary>Splits a fair value.</summary>
    /// <param name="purpose">The accounting designation.</param>
    /// <param name="cumulativeFairValue">The cumulative carrying amount of the derivative.</param>
    /// <param name="cumulativeHypothetical">The cumulative fair value of the hypothetical derivative.</param>
    /// <returns>The split.</returns>
    public static FxEffectivenessSplit Split(string purpose, decimal cumulativeFairValue, decimal cumulativeHypothetical)
    {
        if (string.Equals(purpose, FxHedgePurposes.SpeculativeNonHedge, StringComparison.Ordinal))
        {
            return new FxEffectivenessSplit(Effective: 0m, FxFormat.Money(cumulativeFairValue), OffsetRatio: null, WithinCorridor: null);
        }

        var sameDirection = (cumulativeFairValue > 0m && cumulativeHypothetical > 0m) || (cumulativeFairValue < 0m && cumulativeHypothetical < 0m);
        var effective = 0m;
        if (sameDirection)
        {
            effective = Math.Abs(cumulativeFairValue) <= Math.Abs(cumulativeHypothetical) ? cumulativeFairValue : cumulativeHypothetical;
        }

        decimal? ratio = null;
        bool? within = null;
        if (cumulativeHypothetical != 0m)
        {
            var computed = Math.Round(Math.Abs(cumulativeFairValue) / Math.Abs(cumulativeHypothetical) * Percent, RatioDecimals, MidpointRounding.AwayFromZero);
            ratio = computed;
            within = sameDirection && computed >= FxHedgingDefaults.EffectivenessLow && computed <= FxHedgingDefaults.EffectivenessHigh;
        }

        return new FxEffectivenessSplit(FxFormat.Money(effective), FxFormat.Money(cumulativeFairValue - effective), ratio, within);
    }
}
