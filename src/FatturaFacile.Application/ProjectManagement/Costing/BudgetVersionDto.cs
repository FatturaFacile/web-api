// <copyright file="BudgetVersionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Costing;

/// <summary>A version of a budget.</summary>
public sealed record BudgetVersionDto
{
    /// <summary>Gets the number.</summary>
    public int VersionNumber { get; init; }

    /// <summary>Gets the reason.</summary>
    public string RevisionReason { get; init; } = string.Empty;

    /// <summary>Gets the cost budget.</summary>
    public decimal TotalCostBudget { get; init; }

    /// <summary>Gets the revenue budget.</summary>
    public decimal TotalRevenueBudget { get; init; }

    /// <summary>Gets a value indicating whether it is a baseline.</summary>
    public bool IsBaseline { get; init; }

    /// <summary>Gets who approved.</summary>
    public Guid? ApprovedBy { get; init; }

    /// <summary>Gets when it was written.</summary>
    public DateTime CreatedAt { get; init; }
}
