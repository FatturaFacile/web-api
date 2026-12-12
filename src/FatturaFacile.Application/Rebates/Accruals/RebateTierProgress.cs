// <copyright file="RebateTierProgress.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Rebates.Accruals;

/// <summary>
/// Where a volume stands on the scale (Laravel "RebateTierCalculator::progress").
/// </summary>
/// <param name="CurrentTier">The step the volume is in, or <see langword="null"/> below the first one.</param>
/// <param name="NextTier">The next step, or <see langword="null"/> at the top.</param>
/// <param name="AccruedRebate">The rebate the volume earns.</param>
/// <param name="DistanceToNext">The volume missing to the next step.</param>
/// <param name="ProgressPercent">How far the volume is between the current and the next step, 0 to 100.</param>
/// <param name="ProjectedRebateAtNext">The rebate the next step earns at its threshold.</param>
/// <param name="ProjectedGain">The rebate gained by reaching the next step.</param>
public sealed record RebateTierProgress(
    RebateTierStep? CurrentTier,
    RebateTierStep? NextTier,
    decimal AccruedRebate,
    decimal? DistanceToNext,
    decimal ProgressPercent,
    decimal? ProjectedRebateAtNext,
    decimal? ProjectedGain);
