// <copyright file="ContributionMarginReportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticalAccounting.Reports;

/// <summary>The contribution margin income statement of the management ledger, with the filters and the optional breakdown.</summary>
public sealed record ContributionMarginReportDto
{
    /// <summary>Gets the filters of the report.</summary>
    public ReportFiltersDto Filters { get; init; } = new();

    /// <summary>Gets the statement of everything the filters select.</summary>
    public MarginStatementDto Statement { get; init; } = new();

    /// <summary>Gets one statement per value of the dimension the report is grouped by; empty without a grouping.</summary>
    public IReadOnlyList<MarginBreakdownDto> Breakdown { get; init; } = [];
}
