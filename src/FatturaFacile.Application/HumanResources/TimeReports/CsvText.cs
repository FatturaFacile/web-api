// <copyright file="CsvText.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.TimeReports;

/// <summary>Writes text into a semicolon separated file.</summary>
public static class CsvText
{
    private const string FormulaStarts = "=+-@\t\r";

    private static readonly char[] Quoted = [';', '"', '\n', '\r'];

    /// <summary>
    /// Escapes a value: a value that a spreadsheet would read as a formula gets a leading apostrophe (CSV injection),
    /// and a value with a separator, quote or line break is quoted.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns>The text to write.</returns>
    public static string Escape(string? value)
    {
        var text = value ?? string.Empty;
        if (text.Length > 0 && FormulaStarts.Contains(text[0], StringComparison.Ordinal))
        {
            text = "'" + text;
        }

        return text.IndexOfAny(Quoted) >= 0 ? "\"" + text.Replace("\"", "\"\"", StringComparison.Ordinal) + "\"" : text;
    }

    /// <summary>Joins the lines of a file with CRLF, closing the last one.</summary>
    /// <param name="lines">The lines.</param>
    /// <returns>The text of the file.</returns>
    public static string Join(IEnumerable<string> lines) => string.Join("\r\n", lines) + "\r\n";
}
