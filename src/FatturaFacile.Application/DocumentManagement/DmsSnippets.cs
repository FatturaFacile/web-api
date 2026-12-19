// <copyright file="DmsSnippets.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Cuts the lines of text around a searched term.</summary>
public static class DmsSnippets
{
    private const int Before = 60;
    private const int After = 100;

    /// <summary>Builds the snippet of the first source that holds the term.</summary>
    /// <param name="term">The searched text.</param>
    /// <param name="sources">The texts to look in, in order of preference.</param>
    /// <returns>The snippet, or <see langword="null"/> when there is no term or no source holds it.</returns>
    public static string? Build(string? term, params string?[] sources)
    {
        ArgumentNullException.ThrowIfNull(sources);
        if (string.IsNullOrWhiteSpace(term))
        {
            return null;
        }

        foreach (var source in sources)
        {
            var at = source?.IndexOf(term, StringComparison.OrdinalIgnoreCase) ?? -1;
            if (source is null || at < 0)
            {
                continue;
            }

            var start = Math.Max(0, at - Before);
            var end = Math.Min(source.Length, at + term.Length + After);
            var text = string.Join(' ', source[start..end].Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
            return (start > 0 ? "..." : string.Empty) + text + (end < source.Length ? "..." : string.Empty);
        }

        return null;
    }
}
