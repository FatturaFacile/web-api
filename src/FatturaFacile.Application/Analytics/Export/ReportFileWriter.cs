// <copyright file="ReportFileWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using System.Text.Json;
using FatturaFacile.Application.Analytics.Pivot;
using FatturaFacile.Application.Ledger.Export;

namespace FatturaFacile.Application.Analytics.Export;

/// <summary>Writes a table as a CSV, workbook or JSON file. Texts that a spreadsheet would run as formulas are neutralised.</summary>
public static class ReportFileWriter
{
    /// <summary>Writes a CSV file.</summary>
    /// <param name="table">The table.</param>
    /// <param name="regional">The regional format; <see langword="null"/> for keys as headers and raw values.</param>
    /// <param name="excel">Whether it is for Excel: semicolons without a locale, and a byte order mark.</param>
    /// <param name="words">The translated captions.</param>
    /// <returns>The bytes.</returns>
    public static byte[] Csv(ExportTable table, RegionalFormat? regional, bool excel, ExportWords words)
    {
        ArgumentNullException.ThrowIfNull(table);
        ArgumentNullException.ThrowIfNull(words);
        var delimiter = regional?.Delimiter ?? (excel ? ';' : ',');
        var text = new StringBuilder();
        Line(text, delimiter, table.Columns.Select(c => LedgerAccountsExporter.Neutralize(regional is null ? c.Key : c.Label)));
        foreach (var row in table.Rows)
        {
            Line(text, delimiter, table.Columns.Select(c => Cell(row.GetValueOrDefault(c.Key), c, regional, words)));
        }

        var content = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false).GetBytes(text.ToString());
        return excel ? [.. Encoding.UTF8.GetPreamble(), .. content] : content;
    }

    /// <summary>Writes a workbook with numbers as numbers.</summary>
    /// <param name="table">The table.</param>
    /// <param name="localized">Whether the headers are labels rather than keys.</param>
    /// <param name="words">The translated captions.</param>
    /// <returns>The bytes.</returns>
    public static byte[] Xlsx(ExportTable table, bool localized, ExportWords words)
    {
        ArgumentNullException.ThrowIfNull(table);
        ArgumentNullException.ThrowIfNull(words);
        var headers = table.Columns.Select(c => LedgerAccountsExporter.Neutralize(localized ? c.Label : c.Key)).ToList();
        IReadOnlyList<IReadOnlyList<object?>> rows =
        [
            .. table.Rows.Select(row => (IReadOnlyList<object?>)[.. table.Columns.Select(c => Typed(row.GetValueOrDefault(c.Key), c, words))]),
        ];
        return new XlsxWorkbookWriter().AddSheet("Report", headers, rows).ToArray();
    }

    /// <summary>Writes metadata, columns, rows and the totals of the additive columns.</summary>
    /// <param name="table">The table.</param>
    /// <param name="dataset">The dataset.</param>
    /// <returns>The bytes.</returns>
    public static byte[] Json(ExportTable table, string dataset)
    {
        ArgumentNullException.ThrowIfNull(table);
        var data = table.Rows.Where(r => r.GetValueOrDefault("__type") is not string type || string.Equals(type, "data", StringComparison.Ordinal)).ToList();
        var totals = table.Columns.Where(c => c.Additive).ToDictionary(
            c => c.Key,
            c => data.Sum(r => FormulaEvaluator.Number(Convert.ToString(r.GetValueOrDefault(c.Key), CultureInfo.InvariantCulture)) ?? 0m).ToString(CultureInfo.InvariantCulture),
            StringComparer.Ordinal);
        return JsonSerializer.SerializeToUtf8Bytes(new
        {
            meta = new { dataset, row_count = table.Rows.Count, truncated = table.Truncated },
            columns = table.Columns.Select(c => new { key = c.Key, label = c.Label, kind = c.Kind, unit = c.Unit }),
            rows = table.Rows,
            totals,
        });
    }

    /// <summary>The cell of a text table.</summary>
    /// <param name="value">The raw value.</param>
    /// <param name="column">The column.</param>
    /// <param name="regional">The regional format.</param>
    /// <param name="words">The translated captions.</param>
    /// <returns>The safe text.</returns>
    public static string Cell(object? value, ExportColumn column, RegionalFormat? regional, ExportWords words)
    {
        ArgumentNullException.ThrowIfNull(column);
        ArgumentNullException.ThrowIfNull(words);
        if (regional is null)
        {
            var raw = Convert.ToString(value is bool flag ? Convert.ToInt32(flag) : value, CultureInfo.InvariantCulture);
            return LedgerAccountsExporter.Neutralize(raw);
        }

        var text = regional.Text(value, column, words.Yes, words.No);

        // A formatted number such as -1'234.00 is not a formula.
        return column.IsNumber ? text : LedgerAccountsExporter.Neutralize(text);
    }

    private static object? Typed(object? value, ExportColumn column, ExportWords words)
    {
        if (value is null)
        {
            return string.Empty;
        }

        if (value is bool flag)
        {
            return flag ? words.Yes : words.No;
        }

        var text = Convert.ToString(value, CultureInfo.InvariantCulture);
        return column.IsNumber && FormulaEvaluator.Number(text) is { } number ? number : LedgerAccountsExporter.Neutralize(text);
    }

    private static void Line(StringBuilder text, char delimiter, IEnumerable<string> cells) =>
        _ = text.AppendJoin(delimiter, cells.Select(c => "\"" + c.Replace("\"", "\"\"", StringComparison.Ordinal) + "\"")).Append("\r\n");
}
