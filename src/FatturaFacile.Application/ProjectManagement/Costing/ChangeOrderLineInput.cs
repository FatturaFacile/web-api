// <copyright file="ChangeOrderLineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Costing;

/// <summary>A change order line as sent.</summary>
public sealed record ChangeOrderLineInput
{
    /// <summary>Gets the category.</summary>
    public Optional<string?> CostCategory { get; init; }

    /// <summary>Gets the description.</summary>
    public Optional<string?> Description { get; init; }

    /// <summary>Gets the quantity change.</summary>
    public Optional<decimal?> QuantityDelta { get; init; }

    /// <summary>Gets the unit cost change.</summary>
    public Optional<decimal?> UnitCostDelta { get; init; }

    /// <summary>Gets the cost change.</summary>
    public Optional<decimal?> TotalCostDelta { get; init; }

    /// <summary>Gets the revenue change.</summary>
    public Optional<decimal?> RevenueDelta { get; init; }
}
