// <copyright file="PrintBindingText.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;

namespace FatturaFacile.Domain.PrintDesigner;

/// <summary>The {{Data.Path}} placeholders of the texts of a template.</summary>
public static partial class PrintBindingText
{
    [GeneratedRegex(@"^\{\{\s*|\s*\}\}$", RegexOptions.None, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Edges { get; }

    [GeneratedRegex(@"\{\{\s*(?<path>[^{}]+?)\s*\}\}", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Placeholders { get; }

    /// <summary>Removes the braces of a placeholder: {{Document.Number}} becomes Document.Number.</summary>
    /// <param name="fieldPath">The placeholder or the path.</param>
    /// <returns>The data path.</returns>
    public static string Strip(string fieldPath)
    {
        ArgumentNullException.ThrowIfNull(fieldPath);
        return Edges.Replace(fieldPath.Trim(), string.Empty).Trim();
    }

    /// <summary>Finds the data paths a text refers to with {{...}}.</summary>
    /// <param name="text">The text.</param>
    /// <returns>The distinct paths, in order of appearance.</returns>
    public static IReadOnlyList<string> Bindings(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        return [.. Placeholders.Matches(text).Select(match => match.Groups["path"].Value).Distinct(StringComparer.Ordinal)];
    }

    /// <summary>Replaces every {{Data.Path}} placeholder of a text.</summary>
    /// <param name="text">The text.</param>
    /// <param name="resolve">Gets the text of a data path.</param>
    /// <returns>The text with the placeholders replaced.</returns>
    public static string Replace(string text, Func<string, string> resolve)
    {
        ArgumentNullException.ThrowIfNull(text);
        ArgumentNullException.ThrowIfNull(resolve);
        return Placeholders.Replace(text, match => resolve(match.Groups["path"].Value));
    }
}
