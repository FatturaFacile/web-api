// <copyright file="DataExportCsv.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;

namespace FatturaFacile.Application.DataExport;

/// <summary>CSV that Excel opens: semicolons, a byte order mark and CRLF. Texts a spreadsheet would run as a formula are neutralised.</summary>
public static class DataExportCsv
{
    /// <summary>The content type.</summary>
    public const string ContentType = "text/csv; charset=utf-8";

    /// <summary>Writes the header and the rows.</summary>
    /// <param name="header">The header.</param>
    /// <param name="rows">The rows.</param>
    /// <returns>The file.</returns>
    public static byte[] Write(IReadOnlyList<string> header, IEnumerable<IReadOnlyList<object?>> rows)
    {
        ArgumentNullException.ThrowIfNull(header);
        ArgumentNullException.ThrowIfNull(rows);
        var text = new StringBuilder().Append((char)0xFEFF);
        Line(text, header);
        foreach (var row in rows)
        {
            Line(text, row);
        }

        return new UTF8Encoding(encoderShouldEmitUTF8Identifier: false).GetBytes(text.ToString());
    }

    private static void Line(StringBuilder text, IEnumerable<object?> cells) => text.AppendJoin(';', cells.Select(Cell)).Append("\r\n");

    private static string Cell(object? value)
    {
        var text = value switch
        {
            null => string.Empty,
            DateOnly day => day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            IFormattable formattable => formattable.ToString(format: null, CultureInfo.InvariantCulture),
            _ => value.ToString() ?? string.Empty,
        };

        // Only free text is neutralised: a negative amount stays a number.
        if (value is string && text.Length > 0 && "=+-@\t\r".AsSpan().Contains(text[0]))
        {
            text = "'" + text;
        }

        return "\"" + text.Replace("\"", "\"\"", StringComparison.Ordinal) + "\"";
    }
}
