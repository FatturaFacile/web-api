// <copyright file="BudgetLineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Costing;

/// <summary>A budget line as sent.</summary>
public sealed record BudgetLineInput
{
    /// <summary>Gets the category.</summary>
    public Optional<string?> CostCategory { get; init; }

    /// <summary>Gets the description.</summary>
    public Optional<string?> Description { get; init; }

    /// <summary>Gets the phase.</summary>
    public Optional<Guid?> PhaseId { get; init; }

    /// <summary>Gets the quantity.</summary>
    public Optional<decimal?> PlannedQuantity { get; init; }

    /// <summary>Gets the unit cost.</summary>
    public Optional<decimal?> PlannedUnitCost { get; init; }

    /// <summary>Gets the cost.</summary>
    public Optional<decimal?> PlannedTotalCost { get; init; }

    /// <summary>Gets the revenue.</summary>
    public Optional<decimal?> PlannedRevenueAmount { get; init; }
}
