// <copyright file="BulkCsvWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Writes quoted CSV with formula neutralization.</summary>
public static class BulkCsvWriter
{
    /// <summary>Writes the rows.</summary>
    /// <param name="rows">The rows.</param>
    /// <param name="delimiter">The delimiter.</param>
    /// <param name="bom">Whether to start with a byte order mark.</param>
    /// <returns>The file.</returns>
    public static byte[] Write(IEnumerable<IReadOnlyList<object?>> rows, string delimiter, bool bom)
    {
        ArgumentNullException.ThrowIfNull(rows);
        var text = new StringBuilder();
        if (bom)
        {
            _ = text.Append((char)0xFEFF);
        }

        foreach (var row in rows)
        {
            _ = text.AppendJoin(delimiter, row.Select(Cell)).Append("\r\n");
        }

        return new UTF8Encoding(encoderShouldEmitUTF8Identifier: false).GetBytes(text.ToString());
    }

    private static string Cell(object? value)
    {
        var text = Convert.ToString(value, CultureInfo.InvariantCulture) ?? string.Empty;
        if (text.Length > 0 && "=+-@\t\r".AsSpan().Contains(text[0]))
        {
            text = "'" + text;
        }

        return "\"" + text.Replace("\"", "\"\"", StringComparison.Ordinal) + "\"";
    }
}
