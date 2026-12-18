// <copyright file="AttCsvWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;

namespace FatturaFacile.Application.Attendance;

/// <summary>Writes a report table as comma separated values, UTF-8 with a byte order mark so that spreadsheets read the accents.</summary>
public static class AttCsvWriter
{
    private const string FormulaStarts = "=+-@\t\r";

    private static readonly char[] Quoted = [',', '"', '\n', '\r'];

    /// <summary>Reads a cell as text; a text a spreadsheet would read as a formula gets a leading apostrophe.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The text.</returns>
    public static string Cell(object? value) => value switch
    {
        null => string.Empty,
        bool flag => flag ? "1" : "0",
        string { Length: > 0 } text when FormulaStarts.Contains(text[0], StringComparison.Ordinal) => "'" + text,
        IFormattable number => number.ToString(format: null, CultureInfo.InvariantCulture),
        _ => value.ToString() ?? string.Empty,
    };

    /// <summary>Writes the table.</summary>
    /// <param name="headings">The headings, in the order of the columns.</param>
    /// <param name="columns">The columns.</param>
    /// <param name="rows">The rows.</param>
    /// <returns>The file.</returns>
    public static byte[] Write(IReadOnlyList<string> headings, IReadOnlyList<string> columns, IReadOnlyList<IReadOnlyDictionary<string, object?>> rows)
    {
        ArgumentNullException.ThrowIfNull(headings);
        ArgumentNullException.ThrowIfNull(columns);
        ArgumentNullException.ThrowIfNull(rows);
        var text = new StringBuilder();
        _ = text.AppendJoin(',', headings.Select(Escape)).Append("\r\n");
        foreach (var row in rows)
        {
            _ = text.AppendJoin(',', columns.Select(c => Escape(Cell(row.GetValueOrDefault(c))))).Append("\r\n");
        }

        return [.. Encoding.UTF8.GetPreamble(), .. Encoding.UTF8.GetBytes(text.ToString())];
    }

    private static string Escape(string value) =>
        value.IndexOfAny(Quoted) >= 0 ? "\"" + value.Replace("\"", "\"\"", StringComparison.Ordinal) + "\"" : value;
}
