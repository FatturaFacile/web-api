// <copyright file="BudgetReportRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Costing;

/// <summary>Budget against commitments and actuals.</summary>
public sealed record BudgetReportRowDto
{
    /// <summary>Gets the category; null on the totals.</summary>
    public string? Category { get; init; }

    /// <summary>Gets the budget.</summary>
    public decimal Budget { get; init; }

    /// <summary>Gets the open commitments.</summary>
    public decimal Committed { get; init; }

    /// <summary>Gets the actual cost.</summary>
    public decimal Actual { get; init; }

    /// <summary>Gets what is left.</summary>
    public decimal Available { get; init; }

    /// <summary>Gets the consumption; null without a budget.</summary>
    public decimal? ConsumedPercentage { get; init; }
}
