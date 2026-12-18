// <copyright file="AttReport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Attendance;

/// <summary>An inspection report: a table of columns and rows, with the extra tables of the kind of report.</summary>
/// <param name="Kind">The kind: <see cref="AttReportKinds"/>.</param>
/// <param name="Jurisdiction">The labour law, CH or IT.</param>
/// <param name="Month">The month (yyyy-MM) of a monthly matrix, null otherwise.</param>
/// <param name="From">The first day (yyyy-MM-dd).</param>
/// <param name="To">The last day (yyyy-MM-dd).</param>
/// <param name="GeneratedAt">The instant the report was built, in UTC.</param>
/// <param name="Columns">The columns of the table.</param>
/// <param name="Rows">The rows: values are text, whole numbers or null.</param>
/// <param name="Extras">The other tables of the report (weekly totals, rectification log, matrix, totals), written after the rows in the JSON.</param>
public sealed record AttReport(
    string Kind,
    string Jurisdiction,
    string? Month,
    string From,
    string To,
    string GeneratedAt,
    IReadOnlyList<string> Columns,
    IReadOnlyList<IReadOnlyDictionary<string, object?>> Rows,
    IReadOnlyDictionary<string, object?> Extras);
