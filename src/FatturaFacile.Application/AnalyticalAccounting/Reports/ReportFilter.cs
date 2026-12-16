// <copyright file="ReportFilter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticalAccounting.Reports;

/// <summary>
/// The query string of the two analytical reports as it was sent (Laravel "ReportQueryRequest"); <see cref="ReportScope"/> is the typed
/// reading of it once the validator has accepted it.
/// </summary>
/// <param name="From">The first posting date, "yyyy-MM-dd".</param>
/// <param name="To">The last posting date, "yyyy-MM-dd", not before the first.</param>
/// <param name="CostCenterId">The cost center.</param>
/// <param name="ProfitCenterId">The profit center.</param>
/// <param name="CenterId">The center the comparison is limited to.</param>
/// <param name="ProjectId">The project.</param>
/// <param name="ProductLineId">The product line.</param>
/// <param name="IncludeDescendants">Whether the filtered centers bring their descendants ("1", "0", "true" or "false").</param>
/// <param name="GroupBy">The dimension of the breakdown: cost_center, profit_center, project or product_line.</param>
/// <param name="Format">The format: json (the default) or csv.</param>
public sealed record ReportFilter(
    string? From = null,
    string? To = null,
    string? CostCenterId = null,
    string? ProfitCenterId = null,
    string? CenterId = null,
    string? ProjectId = null,
    string? ProductLineId = null,
    string? IncludeDescendants = null,
    string? GroupBy = null,
    string? Format = null);
