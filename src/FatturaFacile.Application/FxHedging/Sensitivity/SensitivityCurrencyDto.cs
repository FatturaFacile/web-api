// <copyright file="SensitivityCurrencyDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.Sensitivity;

/// <summary>The effect of a shock on one currency.</summary>
public sealed record SensitivityCurrencyDto
{
    /// <summary>Gets the shock in percent: positive means the currency appreciates against the reporting currency.</summary>
    public decimal ShockPercent { get; init; }

    /// <summary>Gets the result of the open exposure without hedges.</summary>
    public decimal UnhedgedPnl { get; init; }

    /// <summary>Gets the result of the open exposure with the hedges.</summary>
    public decimal HedgedPnl { get; init; }

    /// <summary>Gets what the hedges change.</summary>
    public decimal HedgeEffect { get; init; }

    /// <summary>Gets the effect on the gross margin of the last twelve months without hedges.</summary>
    public decimal MarginImpactUnhedged { get; init; }

    /// <summary>Gets the effect on the gross margin of the last twelve months, reduced by the hedge ratio.</summary>
    public decimal MarginImpactHedged { get; init; }
}
