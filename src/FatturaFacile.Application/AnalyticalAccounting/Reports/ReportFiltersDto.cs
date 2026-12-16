// <copyright file="ReportFiltersDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticalAccounting.Reports;

/// <summary>The filters a contribution margin report was built with.</summary>
public sealed record ReportFiltersDto
{
    /// <summary>Gets the first posting date.</summary>
    public DateOnly? From { get; init; }

    /// <summary>Gets the last posting date.</summary>
    public DateOnly? To { get; init; }

    /// <summary>Gets the cost center.</summary>
    public Guid? CostCenterId { get; init; }

    /// <summary>Gets the profit center.</summary>
    public Guid? ProfitCenterId { get; init; }

    /// <summary>Gets the project.</summary>
    public Guid? ProjectId { get; init; }

    /// <summary>Gets the product line.</summary>
    public Guid? ProductLineId { get; init; }

    /// <summary>Gets a value indicating whether the filtered centers brought their descendants.</summary>
    public bool IncludeDescendants { get; init; }

    /// <summary>Gets the dimension of the breakdown.</summary>
    public string? GroupBy { get; init; }
}
