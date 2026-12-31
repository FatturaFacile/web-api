// <copyright file="ToolMultilineText.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.Documents;

/// <summary>Prepares a text of several lines for printing, keeping its line breaks.</summary>
public static class ToolMultilineText
{
    /// <summary>Rewrites each line with printable characters and drops the empty lines at both ends.</summary>
    /// <param name="value">The text.</param>
    /// <returns>The lines, or <see langword="null"/> when a character has no printable form.</returns>
    public static IReadOnlyList<string>? Lines(string? value)
    {
        List<string> lines = [];
        foreach (var raw in (value ?? string.Empty).ReplaceLineEndings("\n").Split('\n'))
        {
            var line = ToolLatinText.Transliterate(raw);
            if (line is null)
            {
                return null;
            }

            lines.Add(line);
        }

        var first = lines.FindIndex(line => line.Length > 0);
        return first < 0 ? [] : lines.GetRange(first, lines.FindLastIndex(line => line.Length > 0) - first + 1);
    }
}
