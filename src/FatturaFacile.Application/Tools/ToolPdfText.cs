// <copyright file="ToolPdfText.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;

namespace FatturaFacile.Application.Tools;

/// <summary>
/// Prepares text for the plain PDF writer of the tools, which prints Latin-1 only and cuts long lines at a fixed width.
/// </summary>
public static class ToolPdfText
{
    /// <summary>The number of characters of a line of the writer.</summary>
    public const int LineWidth = 90;

    private static readonly NumberFormatInfo SwissMoney = new()
    {
        NumberDecimalSeparator = ".",
        NumberGroupSeparator = "'",
        NumberGroupSizes = [3],
    };

    /// <summary>Replaces the typographic characters outside Latin-1 with plain ones.</summary>
    /// <param name="text">The text.</param>
    /// <returns>The printable text.</returns>
    public static string Clean(string? text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return string.Empty;
        }

        var result = new StringBuilder(text.Length);
        foreach (var character in text)
        {
            _ = character switch
            {
                '\u2018' or '\u2019' => result.Append('\''),
                '\u201C' or '\u201D' => result.Append('"'),
                '\u2013' or '\u2014' or '\u2212' => result.Append('-'),
                '\u2026' => result.Append("..."),
                _ when char.IsWhiteSpace(character) => result.Append(' '),
                _ => result.Append(character),
            };
        }

        return result.ToString();
    }

    /// <summary>Splits a text into lines that the writer does not cut inside a word.</summary>
    /// <param name="text">The text.</param>
    /// <returns>The lines.</returns>
    public static IReadOnlyList<string> Wrap(string? text)
    {
        List<string> lines = [];
        var line = new StringBuilder();
        foreach (var word in Clean(text).Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            if (line.Length > 0 && line.Length + word.Length + 1 > LineWidth)
            {
                lines.Add(line.ToString());
                _ = line.Clear();
            }

            _ = line.Length > 0 ? line.Append(' ').Append(word) : line.Append(word);
        }

        if (line.Length > 0)
        {
            lines.Add(line.ToString());
        }

        return lines;
    }

    /// <summary>Formats an amount with two decimals and apostrophes between thousands.</summary>
    /// <param name="amount">The amount.</param>
    /// <returns>The text.</returns>
    public static string Money(decimal amount) => amount.ToString("N2", SwissMoney);

    /// <summary>Formats a number with at most two decimals.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The text.</returns>
    public static string Number(decimal value) => value.ToString("0.##", CultureInfo.InvariantCulture);

    /// <summary>Formats minutes as hours and minutes ("7:45"), with a leading minus when negative.</summary>
    /// <param name="minutes">The minutes.</param>
    /// <returns>The text.</returns>
    public static string Duration(int minutes)
    {
        var sign = minutes < 0 ? "-" : string.Empty;
        var absolute = Math.Abs(minutes);
        return string.Create(CultureInfo.InvariantCulture, $"{sign}{absolute / 60}:{absolute % 60:00}");
    }
}
