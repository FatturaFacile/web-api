// <copyright file="ReportMetaDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Analytics.Semantic;

/// <summary>The description of one page of a report.</summary>
/// <param name="Dataset">The dataset.</param>
/// <param name="Page">The page.</param>
/// <param name="PerPage">The rows of a page.</param>
/// <param name="Total">The rows of the report.</param>
/// <param name="Pages">The pages.</param>
/// <param name="Truncated">Whether the row limit cut the report.</param>
/// <param name="RowLimit">The row limit.</param>
/// <param name="Period">The period.</param>
/// <param name="ComparisonPeriod">The period compared with.</param>
public sealed record ReportMetaDto(
    string Dataset,
    int Page,
    int PerPage,
    int Total,
    int Pages,
    bool Truncated,
    int RowLimit,
    PeriodWindow? Period,
    PeriodWindow? ComparisonPeriod);
