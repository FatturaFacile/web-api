// <copyright file="AbcBatchCost.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.IndustrialCosting.Allocation;

namespace FatturaFacile.Application.IndustrialCosting.Abc;

/// <summary>The figures of a costed batch.</summary>
/// <param name="Activities">The activity costs.</param>
/// <param name="Overhead">The activity based overhead.</param>
/// <param name="TraditionalOverhead">The volume based overhead.</param>
/// <param name="Structure">The cost tiers.</param>
/// <param name="Revenue">The revenue.</param>
/// <param name="Margin1">The margin after material and labor.</param>
/// <param name="Margin2">The margin after the machine cost.</param>
/// <param name="Margin3">The margin after the activity costs.</param>
/// <param name="MarginPct">The activity based margin percentage.</param>
/// <param name="TraditionalMarginPct">The volume based margin percentage.</param>
public sealed record AbcBatchCost(
    IReadOnlyList<AbcActivityCostDto> Activities,
    decimal Overhead,
    decimal TraditionalOverhead,
    CostStructure Structure,
    decimal Revenue,
    decimal Margin1,
    decimal Margin2,
    decimal Margin3,
    decimal MarginPct,
    decimal TraditionalMarginPct)
{
    /// <summary>Gets a value indicating whether the activity based margin is low and worse than the volume based one.</summary>
    public bool ErodesMargin => Revenue > 0m && MarginPct < AbcSettings.LowMarginThresholdPct && MarginPct < TraditionalMarginPct;
}
