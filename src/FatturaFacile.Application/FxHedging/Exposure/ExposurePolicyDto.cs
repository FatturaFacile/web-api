// <copyright file="ExposurePolicyDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.Exposure;

/// <summary>The hedge ratio policy: the share of the net exposure that should be covered.</summary>
public sealed record ExposurePolicyDto
{
    /// <summary>Gets the lowest ratio, in percent.</summary>
    public decimal MinRatio { get; init; }

    /// <summary>Gets the highest ratio, in percent.</summary>
    public decimal MaxRatio { get; init; }
}
