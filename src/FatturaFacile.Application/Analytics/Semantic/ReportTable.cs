// <copyright file="ReportTable.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Analytics.Semantic;

/// <summary>A whole report, up to the row limit.</summary>
/// <param name="Dataset">The dataset.</param>
/// <param name="Columns">The columns.</param>
/// <param name="Rows">The rows.</param>
/// <param name="Truncated">Whether the row limit cut it.</param>
/// <param name="RowLimit">The row limit.</param>
/// <param name="Period">The period.</param>
/// <param name="ComparisonPeriod">The period compared with.</param>
public sealed record ReportTable(
    string Dataset,
    IReadOnlyList<ReportColumnDto> Columns,
    IReadOnlyList<IReadOnlyDictionary<string, object?>> Rows,
    bool Truncated,
    int RowLimit,
    PeriodWindow? Period,
    PeriodWindow? ComparisonPeriod);
