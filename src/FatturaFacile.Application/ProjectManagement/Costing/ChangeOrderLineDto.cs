// <copyright file="ChangeOrderLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Costing;

/// <summary>The change of one category.</summary>
public sealed record ChangeOrderLineDto
{
    /// <summary>Gets the category.</summary>
    public string CostCategory { get; init; } = string.Empty;

    /// <summary>Gets the description.</summary>
    public string Description { get; init; } = string.Empty;

    /// <summary>Gets the quantity change.</summary>
    public decimal QuantityDelta { get; init; }

    /// <summary>Gets the unit cost change.</summary>
    public decimal UnitCostDelta { get; init; }

    /// <summary>Gets the cost change.</summary>
    public decimal TotalCostDelta { get; init; }

    /// <summary>Gets the revenue change.</summary>
    public decimal RevenueDelta { get; init; }
}
