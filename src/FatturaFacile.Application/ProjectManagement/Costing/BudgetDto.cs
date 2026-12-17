// <copyright file="BudgetDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Costing;

/// <summary>The budget of a project.</summary>
public sealed record BudgetDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the project.</summary>
    public Guid ProjectId { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the latest version.</summary>
    public int CurrentVersionNumber { get; init; }

    /// <summary>Gets the revenue budget.</summary>
    public decimal TotalRevenueBudget { get; init; }

    /// <summary>Gets the cost budget.</summary>
    public decimal TotalCostBudget { get; init; }

    /// <summary>Gets the budget by category.</summary>
    public IReadOnlyDictionary<string, decimal> Categories { get; init; } = new Dictionary<string, decimal>(StringComparer.Ordinal);

    /// <summary>Gets the margin.</summary>
    public decimal ProjectedMarginAmount { get; init; }

    /// <summary>Gets the margin percentage.</summary>
    public decimal ProjectedMarginPercentage { get; init; }

    /// <summary>Gets who approved.</summary>
    public Guid? ApprovedBy { get; init; }

    /// <summary>Gets when it was approved.</summary>
    public DateTime? ApprovedAt { get; init; }

    /// <summary>Gets the lines.</summary>
    public IReadOnlyList<BudgetLineDto> Lines { get; init; } = [];

    /// <summary>Gets the versions.</summary>
    public IReadOnlyList<BudgetVersionDto> Versions { get; init; } = [];

    /// <summary>Gets the report by category, on the show request.</summary>
    public BudgetReportDto? CategoryReport { get; init; }
}
