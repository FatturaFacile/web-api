// <copyright file="RebateTierStep.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Rebates;

namespace FatturaFacile.Application.Rebates.Accruals;

/// <summary>
/// A step of the scale as the calculator reads it: from the threshold of cumulative volume the rate (and the flat amount) applies.
/// </summary>
/// <param name="ThresholdAmount">The cumulative volume from which the step applies.</param>
/// <param name="RatePercent">The rate in percent.</param>
/// <param name="FlatAmount">The flat amount earned on reaching the step, or <see langword="null"/>.</param>
public sealed record RebateTierStep(decimal ThresholdAmount, decimal RatePercent, decimal? FlatAmount)
{
    /// <summary>Reads a step from a tier of an agreement.</summary>
    /// <param name="tier">The tier.</param>
    /// <returns>The step.</returns>
    public static RebateTierStep From(RebateTier tier)
    {
        ArgumentNullException.ThrowIfNull(tier);
        return new RebateTierStep(tier.ThresholdAmount, tier.RatePercent, tier.FlatAmount);
    }
}
