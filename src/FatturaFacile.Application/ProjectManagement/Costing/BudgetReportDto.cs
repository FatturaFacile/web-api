// <copyright file="BudgetReportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Costing;

/// <summary>The report of a budget by category.</summary>
public sealed record BudgetReportDto
{
    /// <summary>Gets the categories.</summary>
    public IReadOnlyList<BudgetReportRowDto> Categories { get; init; } = [];

    /// <summary>Gets the totals.</summary>
    public BudgetReportRowDto Totals { get; init; } = new();
}
