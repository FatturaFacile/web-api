// <copyright file="BudgetVolumeRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Budgeting.Variance;

/// <summary>The volume and price effects of one group.</summary>
public sealed record BudgetVolumeRowDto
{
    /// <summary>Gets the group.</summary>
    public string Key { get; init; } = string.Empty;

    /// <summary>Gets the code.</summary>
    public string? Code { get; init; }

    /// <summary>Gets the name.</summary>
    public string Label { get; init; } = string.Empty;

    /// <summary>Gets the budget.</summary>
    public string Budget { get; init; } = "0.00";

    /// <summary>Gets the actual.</summary>
    public string Actual { get; init; } = "0.00";

    /// <summary>Gets actual minus budget.</summary>
    public string Variance { get; init; } = "0.00";

    /// <summary>Gets a value indicating whether the variance is favourable.</summary>
    public bool IsFavorable { get; init; }

    /// <summary>Gets the budget quantity, by account only.</summary>
    public string? BudgetQuantity { get; init; }

    /// <summary>Gets the actual quantity, by account only.</summary>
    public string? ActualQuantity { get; init; }

    /// <summary>Gets the budget price, by account only.</summary>
    public string? BudgetPrice { get; init; }

    /// <summary>Gets the actual price, by account only.</summary>
    public string? ActualPrice { get; init; }

    /// <summary>Gets the volume effect of the decomposable cells.</summary>
    public string? VolumeVariance { get; init; }

    /// <summary>Gets the price effect of the decomposable cells.</summary>
    public string? PriceVariance { get; init; }

    /// <summary>Gets the variance of the cells that lack a quantity.</summary>
    public string UndecomposedVariance { get; init; } = "0.00";

    /// <summary>Gets a value indicating whether any cell could be decomposed.</summary>
    public bool Decomposable { get; init; }
}
