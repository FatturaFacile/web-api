// <copyright file="BudgetCsvReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;

namespace FatturaFacile.Application.Budgeting.Exchange;

/// <summary>Reads a CSV file separated by semicolons or commas, whichever the first line uses more.</summary>
public static class BudgetCsvReader
{
    /// <summary>Reads the rows, at most <paramref name="limit"/> of them.</summary>
    /// <param name="content">The UTF-8 bytes.</param>
    /// <param name="limit">The most rows to read.</param>
    /// <returns>The rows that are not empty.</returns>
    public static IReadOnlyList<BudgetSheetRow> Read(ReadOnlySpan<byte> content, int limit)
    {
        var text = Encoding.UTF8.GetString(content).TrimStart((char)0xFEFF);
        var end = text.IndexOf('\n', StringComparison.Ordinal);
        var first = end < 0 ? text : text[..end];
        return ReadText(text, first.AsSpan().Count(';') >= first.AsSpan().Count(',') ? ';' : ',', limit);
    }

    /// <summary>Reads delimited text that is already decoded.</summary>
    /// <param name="text">The text.</param>
    /// <param name="delimiter">The cell delimiter.</param>
    /// <param name="limit">The largest number of rows returned.</param>
    /// <returns>The rows that are not blank.</returns>
    public static IReadOnlyList<BudgetSheetRow> ReadText(string text, char delimiter, int limit)
    {
        ArgumentNullException.ThrowIfNull(text);
        var rows = new List<BudgetSheetRow>();
        var cells = new List<string>();
        var cell = new StringBuilder();
        var quoted = false;
        var number = 1;
        var index = 0;
        while (index <= text.Length && rows.Count < limit)
        {
            var atEnd = index == text.Length;
            var current = atEnd ? '\n' : text[index];
            index++;
            if (quoted && !atEnd)
            {
                if (current != '"')
                {
                    _ = cell.Append(current);
                }
                else if (index < text.Length && text[index] == '"')
                {
                    _ = cell.Append('"');
                    index++;
                }
                else
                {
                    quoted = false;
                }
            }
            else if (current == '"' && cell.Length == 0)
            {
                quoted = true;
            }
            else if (current == delimiter || current == '\n')
            {
                cells.Add(cell.ToString().Trim());
                _ = cell.Clear();
                if (current == '\n')
                {
                    if (cells.Exists(c => c.Length > 0))
                    {
                        rows.Add(new BudgetSheetRow(number, [.. cells]));
                    }

                    cells.Clear();
                    number++;
                }
            }
            else
            {
                _ = cell.Append(current);
            }
        }

        return rows;
    }
}
