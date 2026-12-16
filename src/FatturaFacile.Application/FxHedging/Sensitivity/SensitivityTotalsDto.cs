// <copyright file="SensitivityTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.Sensitivity;

/// <summary>The effect of the shocks on all the currencies.</summary>
public sealed record SensitivityTotalsDto
{
    /// <summary>Gets the result of the open exposure without hedges.</summary>
    public decimal UnhedgedPnl { get; init; }

    /// <summary>Gets the result of the open exposure with the hedges.</summary>
    public decimal HedgedPnl { get; init; }

    /// <summary>Gets what the hedges change.</summary>
    public decimal HedgeEffect { get; init; }

    /// <summary>Gets the effect on the gross margin without hedges.</summary>
    public decimal MarginImpactUnhedged { get; init; }

    /// <summary>Gets the effect on the gross margin with the hedges.</summary>
    public decimal MarginImpactHedged { get; init; }

    /// <summary>Gets the gross margin of the last twelve months in the reporting currency.</summary>
    public decimal GrossMarginBase { get; init; }

    /// <summary>Gets the unhedged impact as a percentage of the gross margin, or <see langword="null"/> when the margin is zero.</summary>
    public decimal? MarginPercentUnhedged { get; init; }

    /// <summary>Gets the hedged impact as a percentage of the gross margin, or <see langword="null"/> when the margin is zero.</summary>
    public decimal? MarginPercentHedged { get; init; }

    /// <summary>Gets the difference between the hedged and the unhedged margin impact.</summary>
    public decimal VarianceHedgedVsUnhedged { get; init; }
}
