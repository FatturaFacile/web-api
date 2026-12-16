// <copyright file="CoProductRuleDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ManufacturingCosting.Rules;

/// <summary>A joint cost allocation rule.</summary>
public sealed record CoProductRuleDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the bill of materials.</summary>
    public Guid BomId { get; init; }

    /// <summary>Gets the output item.</summary>
    public Guid ProductItemId { get; init; }

    /// <summary>Gets the output type.</summary>
    public string ProductType { get; init; } = string.Empty;

    /// <summary>Gets the method.</summary>
    public string AllocationMethod { get; init; } = string.Empty;

    /// <summary>Gets the output quantity.</summary>
    public decimal OutputRatioQty { get; init; }

    /// <summary>Gets the sales price.</summary>
    public decimal UnitSalesPrice { get; init; }

    /// <summary>Gets the further processing cost.</summary>
    public decimal FurtherProcessingCostUnit { get; init; }

    /// <summary>Gets the selling cost.</summary>
    public decimal SellingCostUnit { get; init; }

    /// <summary>Gets the physical basis.</summary>
    public decimal PhysicalBasisUnit { get; init; }

    /// <summary>Gets the fixed share.</summary>
    public decimal? FixedPercentage { get; init; }

    /// <summary>Gets or initializes a value indicating whether the rule applies.</summary>
    public bool IsActive { get; init; }
}
