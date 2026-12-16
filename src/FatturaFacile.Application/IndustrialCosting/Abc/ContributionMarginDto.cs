// <copyright file="ContributionMarginDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.IndustrialCosting.Abc;

/// <summary>The contribution margins of a product, family or customer.</summary>
public sealed record ContributionMarginDto
{
    /// <summary>Gets the product, family or customer.</summary>
    public string? Group { get; init; }

    /// <summary>Gets the number of calculations.</summary>
    public int Batches { get; init; }

    /// <summary>Gets the quantity.</summary>
    public decimal Quantity { get; init; }

    /// <summary>Gets the revenue.</summary>
    public decimal Revenue { get; init; }

    /// <summary>Gets margin 1.</summary>
    public decimal Cm1 { get; init; }

    /// <summary>Gets margin 2.</summary>
    public decimal Cm2 { get; init; }

    /// <summary>Gets margin 3.</summary>
    public decimal Cm3 { get; init; }

    /// <summary>Gets margin 1 in percent.</summary>
    public decimal Cm1Pct { get; init; }

    /// <summary>Gets margin 2 in percent.</summary>
    public decimal Cm2Pct { get; init; }

    /// <summary>Gets margin 3 in percent.</summary>
    public decimal Cm3Pct { get; init; }

    /// <summary>Gets the eroding calculations.</summary>
    public int ErodingBatches { get; init; }
}
