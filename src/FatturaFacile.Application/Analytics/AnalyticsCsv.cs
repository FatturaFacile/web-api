// <copyright file="AnalyticsCsv.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using FatturaFacile.Application.Ledger.Export;

namespace FatturaFacile.Application.Analytics;

/// <summary>Excel-compatible CSV: semicolons, UTF-8 with BOM, text neutralised against formula injection.</summary>
public static class AnalyticsCsv
{
    private static readonly char[] Quoted = [';', '"', '\r', '\n'];

    /// <summary>Writes a table.</summary>
    /// <param name="columns">The column names.</param>
    /// <param name="rows">The rows.</param>
    /// <returns>The bytes of the file.</returns>
    public static ReadOnlyMemory<byte> Write(IReadOnlyList<string> columns, IEnumerable<IReadOnlyList<object?>> rows)
    {
        ArgumentNullException.ThrowIfNull(columns);
        ArgumentNullException.ThrowIfNull(rows);
        var text = new StringBuilder();
        AppendLine(text, columns);
        foreach (var row in rows)
        {
            AppendLine(text, row);
        }

        return (byte[])[.. Encoding.UTF8.GetPreamble(), .. Encoding.UTF8.GetBytes(text.ToString())];
    }

    /// <summary>One row per indicator: value, comparison and change.</summary>
    /// <param name="report">The report.</param>
    /// <returns>The bytes of the file.</returns>
    public static ReadOnlyMemory<byte> Summary(KpiReportDto report)
    {
        ArgumentNullException.ThrowIfNull(report);
        return Write(
            ["kpi", "label", "unit", "kind", "value", "comparison_value", "change", "change_percent", "period_from", "period_to", "note"],
            report.Kpis.Select(k => (IReadOnlyList<object?>)[
                k.Key, k.Label, k.Unit, k.Kind, k.Value, k.Comparison?.Value, k.Change, k.ChangePercent,
                report.Period.From, report.Period.To, k.Reason,
            ]));
    }

    private static void AppendLine(StringBuilder text, IEnumerable<object?> cells) =>
        _ = text.AppendJoin(';', cells.Select(Cell)).Append("\r\n");

    private static string Cell(object? value)
    {
        var raw = value switch
        {
            null => string.Empty,
            DateOnly date => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            _ => Convert.ToString(value, CultureInfo.InvariantCulture) ?? string.Empty,
        };
        var safe = LedgerAccountsExporter.Neutralize(raw) ?? string.Empty;
        return safe.IndexOfAny(Quoted) < 0 ? safe : "\"" + safe.Replace("\"", "\"\"", StringComparison.Ordinal) + "\"";
    }
}
