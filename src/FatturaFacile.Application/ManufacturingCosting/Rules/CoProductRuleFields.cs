// <copyright file="CoProductRuleFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ManufacturingCosting.Rules;

/// <summary>The changeable fields of an allocation rule.</summary>
public abstract record CoProductRuleFields
{
    /// <summary>Gets the output type.</summary>
    public Optional<string?> ProductType { get; init; }

    /// <summary>Gets the allocation method.</summary>
    public Optional<string?> AllocationMethod { get; init; }

    /// <summary>Gets the output quantity per base quantity.</summary>
    public Optional<decimal?> OutputRatioQty { get; init; }

    /// <summary>Gets the unit sales price.</summary>
    public Optional<decimal?> UnitSalesPrice { get; init; }

    /// <summary>Gets the further processing cost per unit.</summary>
    public Optional<decimal?> FurtherProcessingCostUnit { get; init; }

    /// <summary>Gets the selling cost per unit.</summary>
    public Optional<decimal?> SellingCostUnit { get; init; }

    /// <summary>Gets the physical basis per unit.</summary>
    public Optional<decimal?> PhysicalBasisUnit { get; init; }

    /// <summary>Gets the fixed share of the joint cost.</summary>
    public Optional<decimal?> FixedPercentage { get; init; }

    /// <summary>Gets a value indicating whether the rule applies.</summary>
    public Optional<bool?> IsActive { get; init; }
}
