// <copyright file="MessagePlaceholders.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.UnitTests.Infrastructure;

/// <summary>
/// Extracts the placeholder names of a UI text: ICU arguments ("{name}", "{count, plural, one {# day} other {# days}}", the branches
/// are searched too) and Laravel-style ":name" tokens. Doubled braces ("{{variable}}") are literal template examples, not placeholders.
/// </summary>
internal static class MessagePlaceholders
{
    /// <summary>
    /// Gets the sorted distinct placeholder names of a text.
    /// </summary>
    /// <param name="text">The text.</param>
    /// <returns>The names ("name" for ICU arguments, ":name" for colon tokens).</returns>
    public static IReadOnlyList<string> Extract(string text)
    {
        var names = new SortedSet<string>(StringComparer.Ordinal);
        Collect(text, names);
        return [.. names];
    }

    private static bool IsIdentifier(string name) =>
        name.Length > 0 && (name.All(char.IsAsciiDigit) || (IsNameStart(name[0]) && name.All(IsNamePart)));

    private static bool IsNameStart(char c) => char.IsAsciiLetter(c) || c == '_';

    private static bool IsNamePart(char c) => char.IsAsciiLetterOrDigit(c) || c is '_' or '.' or '-';

    private static bool IsColonToken(string text, int index)
    {
        if (text[index] != ':' || index + 1 >= text.Length)
        {
            return false;
        }

        var nextOk = char.IsAsciiLetterLower(text[index + 1]) || text[index + 1] == '_';
        var previousOk = index == 0 || !char.IsLetterOrDigit(text[index - 1]);
        return nextOk && previousOk;
    }

    private static void Collect(string text, SortedSet<string> names)
    {
        var i = 0;
        while (i < text.Length)
        {
            var c = text[i];
            if (c == '{')
            {
                var end = FindClosing(text, i);
                if (end < 0)
                {
                    i++;
                    continue;
                }

                Handle(text[(i + 1)..end], names);
                i = end + 1;
            }
            else if (IsColonToken(text, i))
            {
                var j = i + 1;
                while (j < text.Length && (char.IsAsciiLetterOrDigit(text[j]) || text[j] == '_'))
                {
                    j++;
                }

                _ = names.Add(text[i..j]);
                i = j;
            }
            else
            {
                i++;
            }
        }
    }

    private static int FindClosing(string text, int open)
    {
        var depth = 0;
        for (var j = open; j < text.Length; j++)
        {
            if (text[j] == '{')
            {
                depth++;
            }
            else if (text[j] == '}' && --depth == 0)
            {
                return j;
            }
        }

        return -1;
    }

    private static void Handle(string inner, SortedSet<string> names)
    {
        if (inner.Length > 1 && inner[0] == '{' && inner[^1] == '}')
        {
            return;
        }

        var comma = inner.IndexOf(',', StringComparison.Ordinal);
        var name = (comma < 0 ? inner : inner[..comma]).Trim();
        if (!IsIdentifier(name))
        {
            Collect(inner, names);
            return;
        }

        _ = names.Add(name);
        if (comma < 0)
        {
            return;
        }

        var rest = inner[(comma + 1)..];
        var second = rest.IndexOf(',', StringComparison.Ordinal);
        if (second < 0 || rest[..second].Trim() is not ("plural" or "select" or "selectordinal"))
        {
            return;
        }

        var body = rest[(second + 1)..];
        var k = 0;
        while (k < body.Length)
        {
            if (body[k] != '{')
            {
                k++;
                continue;
            }

            var end = FindClosing(body, k);
            if (end < 0)
            {
                return;
            }

            Collect(body[(k + 1)..end], names);
            k = end + 1;
        }
    }
}
