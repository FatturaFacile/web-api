// <copyright file="CsvDocument.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Application.Ledger.Export;

namespace FatturaFacile.Application.AgentCommissions.Exports;

/// <summary>
/// Writes rows as the PHP "fputcsv" does (delimiter ";", enclosure double quote, escape character backslash, lines ending with a
/// line feed), preceded by the UTF-8 byte order mark so that Excel opens the file, after neutralising the cells that a
/// spreadsheet would run as a formula (Laravel "CsvFormulaNeutralizer").
/// </summary>
public static class CsvDocument
{
    private const char Delimiter = ';';
    private const char Enclosure = '"';
    private const char Escape = '\\';

    private static readonly char[] EnclosureTriggers = [Delimiter, Enclosure, Escape, '\n', '\r', '\t', ' '];

    /// <summary>Builds the file.</summary>
    /// <param name="rows">The rows; the first one is the header.</param>
    /// <returns>The bytes of the file, with the byte order mark.</returns>
    public static byte[] ToBytes(IEnumerable<IReadOnlyList<string>> rows)
    {
        ArgumentNullException.ThrowIfNull(rows);
        var text = new StringBuilder();
        foreach (var row in rows)
        {
            text.AppendJoin(Delimiter, row.Select(cell => Field(LedgerAccountsExporter.Neutralize(cell))));
            _ = text.Append('\n');
        }

        return [.. Encoding.UTF8.GetPreamble(), .. Encoding.UTF8.GetBytes(text.ToString())];
    }

    private static string Field(string value)
    {
        if (value.IndexOfAny(EnclosureTriggers) < 0)
        {
            return value;
        }

        var field = new StringBuilder().Append(Enclosure);
        var escaped = false;
        foreach (var character in value)
        {
            if (character == Escape)
            {
                escaped = true;
            }
            else if (!escaped && character == Enclosure)
            {
                _ = field.Append(Enclosure);
            }
            else
            {
                escaped = false;
            }

            _ = field.Append(character);
        }

        return field.Append(Enclosure).ToString();
    }
}
