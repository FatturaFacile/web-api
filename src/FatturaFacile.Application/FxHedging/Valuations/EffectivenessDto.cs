// <copyright file="EffectivenessDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.Valuations;

/// <summary>The dollar-offset test of a valuation.</summary>
public sealed record EffectivenessDto
{
    /// <summary>Gets the ratio of the change of the derivative to the change of the hypothetical derivative, in percent.</summary>
    public decimal? OffsetRatio { get; init; }

    /// <summary>Gets whether the ratio lies in the 80 to 125 percent corridor.</summary>
    public bool? WithinCorridor { get; init; }
}
