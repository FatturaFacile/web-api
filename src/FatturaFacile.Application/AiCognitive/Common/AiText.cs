// <copyright file="AiText.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.RegularExpressions;

namespace FatturaFacile.Application.AiCognitive.Common;

/// <summary>
/// Text helpers of the AI layer: the model's answers and the sources are untrusted text.
/// </summary>
public static partial class AiText
{
    [GeneratedRegex(@"<[^>]*>", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Markup { get; }

    /// <summary>Cuts a text to a number of characters without splitting a surrogate pair.</summary>
    /// <param name="text">The text.</param>
    /// <param name="max">The most characters.</param>
    /// <returns>The text, at most <paramref name="max"/> characters long.</returns>
    public static string Truncate(string text, int max)
    {
        ArgumentNullException.ThrowIfNull(text);
        ArgumentOutOfRangeException.ThrowIfNegative(max);
        if (text.Length <= max)
        {
            return text;
        }

        var length = max > 0 && char.IsHighSurrogate(text[max - 1]) ? max - 1 : max;
        return text[..length];
    }

    /// <summary>Cleans a value of a model: no markup, trimmed and bounded.</summary>
    /// <param name="text">The value.</param>
    /// <param name="max">The most characters.</param>
    /// <returns>The text, or <see langword="null"/> when nothing is left.</returns>
    public static string? Clean(string? text, int max)
    {
        if (text is null)
        {
            return null;
        }

        var stripped = Markup.Replace(text, string.Empty).Trim();
        return stripped.Length == 0 ? null : Truncate(stripped, max);
    }

    /// <summary>Reads a number the way a model writes it: a JSON number or a string of one.</summary>
    /// <param name="text">The text.</param>
    /// <param name="value">The number.</param>
    /// <returns>True when the text is a number.</returns>
    public static bool TryNumber(string? text, out decimal value) =>
        decimal.TryParse(text?.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out value);
}
