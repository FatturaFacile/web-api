// <copyright file="PcrePattern.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;

namespace FatturaFacile.Domain.AiGovernance;

/// <summary>
/// Reads the patterns of a policy, written with the delimiters and modifiers of the PHP ("/AB\d{6}/i"), as .NET expressions.
/// </summary>
public static class PcrePattern
{
    private const string Modifiers = "imsxuADSUXJn";

    private static readonly TimeSpan CompileTimeout = TimeSpan.FromSeconds(1);

    /// <summary>Parses a pattern.</summary>
    /// <param name="pattern">The pattern with its delimiters.</param>
    /// <returns>The expression, or null when the pattern is not valid.</returns>
    public static Regex? TryParse(string? pattern)
    {
        if (string.IsNullOrEmpty(pattern) || char.IsLetterOrDigit(pattern[0]) || pattern[0] == '\\' || char.IsWhiteSpace(pattern[0]))
        {
            return null;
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
            return null;
        }

        var flags = pattern[(end + 1)..];
        return flags.Any(flag => !Modifiers.Contains(flag, StringComparison.Ordinal)) ? null : Compile(pattern[1..end], flags);
    }

    private static Regex? Compile(string expression, string flags)
    {
        var options = RegexOptions.CultureInvariant;
        options |= flags.Contains('i', StringComparison.Ordinal) ? RegexOptions.IgnoreCase : RegexOptions.None;
        options |= flags.Contains('m', StringComparison.Ordinal) ? RegexOptions.Multiline : RegexOptions.None;
        options |= flags.Contains('s', StringComparison.Ordinal) ? RegexOptions.Singleline : RegexOptions.None;
        options |= flags.Contains('x', StringComparison.Ordinal) ? RegexOptions.IgnorePatternWhitespace : RegexOptions.None;
        try
        {
            return new Regex(expression, options, CompileTimeout);
        }
        catch (ArgumentException)
        {
            return null;
        }
    }
}
