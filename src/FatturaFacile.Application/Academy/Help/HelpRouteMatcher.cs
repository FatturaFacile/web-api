// <copyright file="HelpRouteMatcher.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Academy.Help;

/// <summary>
/// Matches an ERP route against the patterns of the help articles: ":name" matches one segment, a trailing "*" any rest.
/// </summary>
public static class HelpRouteMatcher
{
    /// <summary>The score of a pattern that does not match.</summary>
    public const int NoMatch = -1;

    /// <summary>
    /// Reduces a route or address to its path, with one leading slash and no trailing one.
    /// </summary>
    /// <param name="route">The route, possibly with host, query string or fragment.</param>
    /// <returns>The path.</returns>
    public static string Normalise(string route)
    {
        ArgumentNullException.ThrowIfNull(route);
        var path = route;
        var end = path.AsSpan().IndexOfAny('?', '#');
        if (end >= 0)
        {
            path = path[..end];
        }

        var scheme = path.IndexOf("://", StringComparison.Ordinal);
        var authority = scheme > 0 && !path[..scheme].Contains('/', StringComparison.Ordinal) ? scheme + 3 : -1;
        if (authority < 0 && path.StartsWith("//", StringComparison.Ordinal))
        {
            authority = 2;
        }

        if (authority >= 0)
        {
            var slash = path.IndexOf('/', authority, StringComparison.Ordinal);
            path = slash < 0 ? string.Empty : path[slash..];
        }

        return "/" + path.Trim('/');
    }

    /// <summary>
    /// Scores a pattern against a normalised path.
    /// </summary>
    /// <param name="pattern">The pattern.</param>
    /// <param name="path">The normalised path.</param>
    /// <returns><see cref="NoMatch"/>, or the number of literal segments (more is more specific).</returns>
    public static int Score(string pattern, string path)
    {
        ArgumentNullException.ThrowIfNull(pattern);
        ArgumentNullException.ThrowIfNull(path);
        var expected = Normalise(pattern).Trim('/').Split('/').ToList();
        var actual = path.Trim('/').Split('/').ToList();
        if (string.Equals(expected[^1], "*", StringComparison.Ordinal))
        {
            expected.RemoveAt(expected.Count - 1);
            if (actual.Count < expected.Count)
            {
                return NoMatch;
            }

            actual = actual.GetRange(0, expected.Count);
        }

        if (expected.Count != actual.Count)
        {
            return NoMatch;
        }

        var literals = 0;
        for (var index = 0; index < expected.Count; index++)
        {
            if (expected[index] is [':', ..])
            {
                continue;
            }

            if (!string.Equals(expected[index], actual[index], StringComparison.Ordinal))
            {
                return NoMatch;
            }

            literals++;
        }

        return literals;
    }
}
