// <copyright file="PiiPatternSyntax.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;

namespace FatturaFacile.Application.AiGovernance.Policy;

/// <summary>
/// The check of a custom pattern of a detector: a PCRE expression with delimiters and optional modifiers ("/\bAB\d{6}\b/i"), as
/// PHP "preg_match" reads it, that compiles.
/// </summary>
public static class PiiPatternSyntax
{
    private const string Modifiers = "imsxuADSUXJn";

    private static readonly TimeSpan CompileTimeout = TimeSpan.FromSeconds(1);

    /// <summary>Determines whether a pattern is a delimited expression that compiles.</summary>
    /// <param name="pattern">The pattern.</param>
    /// <returns>True when the pattern is valid.</returns>
    public static bool IsValid(string? pattern)
    {
        if (string.IsNullOrEmpty(pattern) || char.IsLetterOrDigit(pattern[0]) || pattern[0] == '\\' || char.IsWhiteSpace(pattern[0]))
        {
            return false;
        }

        var closing = pattern[0] switch
        {
            '(' => ')',
            '[' => ']',
            '{' => '}',
            '<' => '>',
            var same => same,
        };
        var end = pattern.AsSpan().LastIndexOf(closing);
        if (end < 1)
        {
            return false;
        }

        var flags = pattern[(end + 1)..];
        if (flags.Any(flag => !Modifiers.Contains(flag, StringComparison.Ordinal)))
        {
            return false;
        }

        var options = RegexOptions.CultureInvariant;
        options |= flags.Contains('i', StringComparison.Ordinal) ? RegexOptions.IgnoreCase : RegexOptions.None;
        options |= flags.Contains('m', StringComparison.Ordinal) ? RegexOptions.Multiline : RegexOptions.None;
        options |= flags.Contains('s', StringComparison.Ordinal) ? RegexOptions.Singleline : RegexOptions.None;
        options |= flags.Contains('x', StringComparison.Ordinal) ? RegexOptions.IgnorePatternWhitespace : RegexOptions.None;
        try
        {
            _ = new Regex(pattern[1..end], options, CompileTimeout);
            return true;
        }
        catch (ArgumentException)
        {
            return false;
        }
    }
}
