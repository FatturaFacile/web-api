// <copyright file="BomCostComparisonDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Plm.BomDiff;

/// <summary>The rolled up material cost of both sides.</summary>
public sealed record BomCostComparisonDto
{
    /// <summary>Gets the older cost.</summary>
    public decimal BeforeTotalCost { get; init; }

    /// <summary>Gets the newer cost.</summary>
    public decimal AfterTotalCost { get; init; }

    /// <summary>Gets the change.</summary>
    public decimal CostDelta { get; init; }

    /// <summary>Gets the change in percent, zero without an older cost.</summary>
    public decimal CostDeltaPercentage { get; init; }
}
