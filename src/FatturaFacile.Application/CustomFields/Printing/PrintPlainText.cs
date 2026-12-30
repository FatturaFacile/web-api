// <copyright file="PrintPlainText.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.RegularExpressions;

namespace FatturaFacile.Application.CustomFields.Printing;

/// <summary>Reduces sanitised HTML and typographic characters to what the PDF font can write.</summary>
public static partial class PrintPlainText
{
    [GeneratedRegex(@"<br>|<hr[^>]*>|</(p|div|li|tr|table|h[1-6]|blockquote|pre|ul|ol|caption)>", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 2000)]
    private static partial Regex BreakPattern { get; }

    [GeneratedRegex("<[^>]*>", RegexOptions.None, matchTimeoutMilliseconds: 2000)]
    private static partial Regex TagPattern { get; }

    /// <summary>Gets the lines of text of a sanitised fragment.</summary>
    /// <param name="html">The fragment.</param>
    /// <returns>The lines that hold text.</returns>
    public static IReadOnlyList<string> Of(string html)
    {
        ArgumentNullException.ThrowIfNull(html);
        var text = BreakPattern.Replace(html.ReplaceLineEndings(" "), "\n");
        text = text.Replace("<li>", "- ", StringComparison.Ordinal).Replace("</td>", "  ", StringComparison.Ordinal).Replace("</th>", "  ", StringComparison.Ordinal);
        text = WebUtility.HtmlDecode(TagPattern.Replace(text, string.Empty));
        return [.. text.Split('\n', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)];
    }

    /// <summary>Replaces the usual typographic characters that are outside Latin-1.</summary>
    /// <param name="text">The text.</param>
    /// <returns>The text the font can write.</returns>
    public static string Latin(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        return text.Replace('\u202F', ' ')
            .Replace('\u2013', '-')
            .Replace('\u2014', '-')
            .Replace('\u2018', '\'')
            .Replace('\u2019', '\'')
            .Replace('\u201C', '"')
            .Replace('\u201D', '"')
            .Replace("\u2026", "...", StringComparison.Ordinal)
            .Replace('\u2713', '+')
            .Replace("\r", string.Empty, StringComparison.Ordinal);
    }
}
