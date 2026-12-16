// <copyright file="AbcDetailDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.IndustrialCosting.Abc;

/// <summary>What a computation shows beside the stored figures.</summary>
public sealed record AbcDetailDto
{
    /// <summary>Gets the activity based overhead.</summary>
    public decimal AbcOverhead { get; init; }

    /// <summary>Gets the volume based overhead.</summary>
    public decimal TraditionalOverhead { get; init; }

    /// <summary>Gets the revenue.</summary>
    public decimal Revenue { get; init; }

    /// <summary>Gets the activity based margin percentage.</summary>
    public decimal AbcMarginPct { get; init; }

    /// <summary>Gets the volume based margin percentage.</summary>
    public decimal TraditionalMarginPct { get; init; }

    /// <summary>Gets the idle capacity cost left out.</summary>
    public decimal ExcludedSubActivity { get; init; }
}
