// <copyright file="DssLineVarianceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>The change of one income statement figure.</summary>
/// <param name="Delta">The change.</param>
/// <param name="DeltaPct">The change in percent; null without a baseline.</param>
public sealed record DssLineVarianceDto(decimal Delta, decimal? DeltaPct)
{
    /// <summary>The change from a baseline to the actual.</summary>
    /// <param name="baseline">The baseline.</param>
    /// <param name="actual">The actual.</param>
    /// <returns>The change.</returns>
    public static DssLineVarianceDto Of(decimal baseline, decimal actual) => new(
        Math.Round(actual - baseline, 4, MidpointRounding.AwayFromZero),
        baseline == 0m ? null : Math.Round((actual - baseline) / Math.Abs(baseline) * 100m, 2, MidpointRounding.AwayFromZero));
}
