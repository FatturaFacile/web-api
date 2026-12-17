// <copyright file="BudgetLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Costing;

/// <summary>A line of a budget.</summary>
public sealed record BudgetLineDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the phase.</summary>
    public Guid? PhaseId { get; init; }

    /// <summary>Gets the category.</summary>
    public string CostCategory { get; init; } = string.Empty;

    /// <summary>Gets the description.</summary>
    public string Description { get; init; } = string.Empty;

    /// <summary>Gets the quantity.</summary>
    public decimal PlannedQuantity { get; init; }

    /// <summary>Gets the unit cost.</summary>
    public decimal PlannedUnitCost { get; init; }

    /// <summary>Gets the cost.</summary>
    public decimal PlannedTotalCost { get; init; }

    /// <summary>Gets the revenue.</summary>
    public decimal PlannedRevenueAmount { get; init; }
}
