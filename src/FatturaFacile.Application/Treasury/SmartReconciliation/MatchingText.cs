// <copyright file="MatchingText.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;

namespace FatturaFacile.Application.Treasury.SmartReconciliation;

/// <summary>The text comparisons of the engine.</summary>
public static partial class MatchingText
{
    private const int MinIdentifierLength = 8;

    private const int MinNumberLengthForTypo = 5;

    private const int MinContainedName = 4;

    [GeneratedRegex("[^A-Z0-9]+", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex NotAlphanumeric { get; }

    [GeneratedRegex(@"[^\p{L}\p{N}]+", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex NotWord { get; }

    [GeneratedRegex(@"\b(s\.?\s?r\.?\s?l\.?s?|s\.?\s?p\.?\s?a\.?|s\.?\s?a\.?\s?s\.?|s\.?\s?n\.?\s?c\.?|ag|gmbh|sagl|sa|ltd|inc|srl|spa)\b", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex LegalForms { get; }

    /// <summary>Upper cases a value and drops everything but letters and digits.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The compact value.</returns>
    public static string Compact(string? value) =>
        string.Concat((value ?? string.Empty).Where(char.IsAsciiLetterOrDigit)).ToUpperInvariant();

    /// <summary>Splits a text in upper case alphanumeric tokens.</summary>
    /// <param name="value">The text.</param>
    /// <returns>The tokens.</returns>
    public static IReadOnlyList<string> Tokens(string? value) =>
        NotAlphanumeric.Split((value ?? string.Empty).ToUpperInvariant()).Where(t => t.Length > 0).ToList();

    /// <summary>Tells whether a text names a tax identifier as a whole word.</summary>
    /// <param name="text">The text.</param>
    /// <param name="identifier">The VAT number or fiscal code.</param>
    /// <returns><see langword="true"/> when it does.</returns>
    public static bool Mentions(string text, string? identifier)
    {
        ArgumentNullException.ThrowIfNull(text);
        var wanted = (identifier ?? string.Empty).Trim().ToUpperInvariant();
        if (wanted.Length < MinIdentifierLength)
        {
            return false;
        }

        var haystack = text.ToUpperInvariant();
        for (var at = haystack.IndexOf(wanted, StringComparison.Ordinal); at >= 0; at = haystack.IndexOf(wanted, at + 1, StringComparison.Ordinal))
        {
            var end = at + wanted.Length;
            if ((at == 0 || !char.IsAsciiLetterOrDigit(haystack[at - 1])) && (end == haystack.Length || !char.IsAsciiLetterOrDigit(haystack[end])))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Tells whether two names are the same counterparty, ignoring legal forms and punctuation.</summary>
    /// <param name="name">The name of the movement.</param>
    /// <param name="legalName">The name of the contact.</param>
    /// <param name="threshold">The minimum similarity, 0 to 1.</param>
    /// <returns><see langword="true"/> when they match.</returns>
    public static bool NameMatches(string? name, string? legalName, decimal threshold)
    {
        var left = Normalize(name);
        var right = Normalize(legalName);
        if (left.Length == 0 || right.Length == 0)
        {
            return false;
        }

        if (left.Contains(right, StringComparison.Ordinal) || right.Contains(left, StringComparison.Ordinal))
        {
            return Math.Min(left.Length, right.Length) >= MinContainedName;
        }

        var similarity = 2m * CommonCharacters(left, right) / (left.Length + right.Length);
        return similarity >= threshold;
    }

    /// <summary>Tells whether some token (or up to three joined tokens) is one substitution away from the number.</summary>
    /// <param name="number">The compact document number.</param>
    /// <param name="tokens">The tokens of the text.</param>
    /// <returns><see langword="true"/> when one is.</returns>
    public static bool OneTypo(string number, IReadOnlyList<string> tokens)
    {
        ArgumentNullException.ThrowIfNull(number);
        ArgumentNullException.ThrowIfNull(tokens);
        if (number.Length < MinNumberLengthForTypo)
        {
            return false;
        }

        for (var index = 0; index < tokens.Count; index++)
        {
            for (var size = 1; size <= 3; size++)
            {
                var window = string.Concat(tokens.Skip(index).Take(size));
                if (window.Length == number.Length && window.Zip(number).Where(pair => pair.First != pair.Second).Take(2).Count() == 1)
                {
                    return true;
                }
            }
        }

        return false;
    }

    private static string Normalize(string? name)
    {
        var text = LegalForms.Replace((name ?? string.Empty).Trim().ToLowerInvariant(), " ");
        return NotWord.Replace(text, " ").Trim();
    }

    /// <summary>The same count as PHP "similar_text": the longest common substring, then recursively on both sides of it.</summary>
    /// <param name="left">The first text.</param>
    /// <param name="right">The second text.</param>
    /// <returns>The number of common characters.</returns>
    private static int CommonCharacters(string left, string right)
    {
        var best = 0;
        var leftAt = 0;
        var rightAt = 0;
        for (var i = 0; i < left.Length; i++)
        {
            for (var j = 0; j < right.Length; j++)
            {
                var length = 0;
                while (i + length < left.Length && j + length < right.Length && left[i + length] == right[j + length])
                {
                    length++;
                }

                if (length > best)
                {
                    (best, leftAt, rightAt) = (length, i, j);
                }
            }
        }

        return best == 0
            ? 0
            : best + CommonCharacters(left[..leftAt], right[..rightAt]) + CommonCharacters(left[(leftAt + best)..], right[(rightAt + best)..]);
    }
}
