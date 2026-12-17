// <copyright file="QmcCopqDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.QualityMaintenance.Kpis;

/// <summary>The cost of poor quality.</summary>
public sealed record QmcCopqDto
{
    /// <summary>Gets the actual cost of the non-conformities of the period.</summary>
    public decimal ActualCost { get; init; }

    /// <summary>Gets the estimated cost of those still open.</summary>
    public decimal EstimatedOpenCost { get; init; }

    /// <summary>Gets the sum of both.</summary>
    public decimal Total { get; init; }
}
