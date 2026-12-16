// <copyright file="HedgePolicyDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.Options;

/// <summary>The share of the net exposure the policy wants covered.</summary>
public sealed record HedgePolicyDto
{
    /// <summary>Gets the lowest ratio in percent.</summary>
    public decimal MinRatio { get; init; }

    /// <summary>Gets the highest ratio in percent.</summary>
    public decimal MaxRatio { get; init; }
}
