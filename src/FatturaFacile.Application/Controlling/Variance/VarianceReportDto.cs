// <copyright file="VarianceReportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Controlling.Variance;

/// <summary>The variance analysis of a period.</summary>
public sealed record VarianceReportDto
{
    /// <summary>Gets the grouping dimension.</summary>
    public string GroupBy { get; init; } = string.Empty;

    /// <summary>Gets the period mode.</summary>
    public string PeriodMode { get; init; } = string.Empty;

    /// <summary>Gets the fiscal year.</summary>
    public int FiscalYear { get; init; }

    /// <summary>Gets the month.</summary>
    public int Month { get; init; }

    /// <summary>Gets the budget.</summary>
    public Guid? BudgetId { get; init; }

    /// <summary>Gets the rolling forecast.</summary>
    public Guid? ForecastId { get; init; }

    /// <summary>Gets the groups, by label.</summary>
    public IReadOnlyList<VarianceRowDto> Data { get; init; } = [];

    /// <summary>Gets the totals.</summary>
    public required VarianceTotalsDto Totals { get; init; }
}
