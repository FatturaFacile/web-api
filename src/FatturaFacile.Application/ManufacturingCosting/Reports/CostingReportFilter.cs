// <copyright file="CostingReportFilter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ManufacturingCosting.Reports;

/// <summary>The filters of the variance analysis, the WIP schedule and their export.</summary>
public sealed record CostingReportFilter
{
    /// <summary>Gets the first settlement date.</summary>
    public string? From { get; init; }

    /// <summary>Gets the last settlement date.</summary>
    public string? To { get; init; }

    /// <summary>Gets the department.</summary>
    public string? DepartmentCode { get; init; }

    /// <summary>Gets the work center.</summary>
    public string? WorkCenterId { get; init; }

    /// <summary>Gets the item.</summary>
    public string? ItemId { get; init; }

    /// <summary>Gets the cause group.</summary>
    public string? Category { get; init; }

    /// <summary>Gets the statutory standard.</summary>
    public string? Standard { get; init; }

    /// <summary>Gets the fiscal year of the WIP schedule.</summary>
    public string? FiscalYear { get; init; }
}
