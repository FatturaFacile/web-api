// <copyright file="VarianceFilter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Controlling.Variance;

/// <summary>The query string of the variance reports, as sent.</summary>
public sealed record VarianceFilter
{
    /// <summary>Gets the budget.</summary>
    public string? BudgetId { get; init; }

    /// <summary>Gets the rolling forecast.</summary>
    public string? ForecastId { get; init; }

    /// <summary>Gets the grouping dimension.</summary>
    public string? GroupBy { get; init; }

    /// <summary>Gets the period mode.</summary>
    public string? PeriodMode { get; init; }

    /// <summary>Gets the month.</summary>
    public string? Month { get; init; }

    /// <summary>Gets the fiscal year.</summary>
    public string? FiscalYear { get; init; }
}
