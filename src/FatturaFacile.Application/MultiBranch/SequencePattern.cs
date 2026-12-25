// <copyright file="SequencePattern.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.RegularExpressions;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Renders the number of a sequence from its pattern; without "{{Seq}}" the progressive number is appended.</summary>
public static partial class SequencePattern
{
    private const string Year = "{{Year}}";
    private const string BranchCode = "{{BranchCode}}";
    private const string ActivityCode = "{{ActivityCode}}";
    private const string Sequence = "{{Seq}}";

    private static readonly string[] Tokens = [Year, BranchCode, ActivityCode, Sequence];

    [GeneratedRegex(@"\{\{[^{}]*\}\}", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex TokenPattern { get; }

    /// <summary>Gets the placeholders of a pattern that are not supported.</summary>
    /// <param name="pattern">The pattern.</param>
    /// <returns>The distinct unknown placeholders.</returns>
    public static IReadOnlyList<string> UnknownTokens(string pattern)
    {
        ArgumentNullException.ThrowIfNull(pattern);
        return [.. TokenPattern.Matches(pattern).Select(static m => m.Value).Where(static t => !Tokens.Contains(t, StringComparer.Ordinal)).Distinct(StringComparer.Ordinal)];
    }

    /// <summary>Tells whether a pattern prints the code of the separate activity.</summary>
    /// <param name="pattern">The pattern.</param>
    /// <returns><see langword="true"/> when it does.</returns>
    public static bool UsesActivity(string pattern)
    {
        ArgumentNullException.ThrowIfNull(pattern);
        return pattern.Contains(ActivityCode, StringComparison.Ordinal);
    }

    /// <summary>Renders a number.</summary>
    /// <param name="pattern">The pattern.</param>
    /// <param name="year">The fiscal year.</param>
    /// <param name="branchCode">The code of the branch.</param>
    /// <param name="activityCode">The code of the separate activity, when any.</param>
    /// <param name="number">The progressive number.</param>
    /// <param name="padding">The digits of the number.</param>
    /// <returns>The number as printed.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The pattern cannot be rendered.</exception>
    public static string Render(string pattern, int year, string branchCode, string? activityCode, long number, int padding)
    {
        var unknown = UnknownTokens(pattern);
        if (unknown.Count > 0)
        {
            throw MultiBranchErrors.PatternTokenUnknown(string.Join(", ", unknown));
        }

        if (UsesActivity(pattern) && string.IsNullOrEmpty(activityCode))
        {
            throw MultiBranchErrors.PatternActivityMissing();
        }

        var digits = number.ToString(CultureInfo.InvariantCulture).PadLeft(Math.Max(1, padding), '0');
        var rendered = pattern
            .Replace(Year, year.ToString(CultureInfo.InvariantCulture), StringComparison.Ordinal)
            .Replace(BranchCode, branchCode, StringComparison.Ordinal)
            .Replace(ActivityCode, activityCode ?? string.Empty, StringComparison.Ordinal);
        return rendered.Contains(Sequence, StringComparison.Ordinal) ? rendered.Replace(Sequence, digits, StringComparison.Ordinal) : rendered + digits;
    }

    /// <summary>Renders a number, giving nothing when there is no number or the pattern cannot be rendered.</summary>
    /// <param name="pattern">The pattern.</param>
    /// <param name="year">The fiscal year.</param>
    /// <param name="branchCode">The code of the branch.</param>
    /// <param name="activityCode">The code of the separate activity, when any.</param>
    /// <param name="number">The progressive number.</param>
    /// <param name="padding">The digits of the number.</param>
    /// <returns>The number as printed, or <see langword="null"/>.</returns>
    public static string? TryRender(string pattern, int year, string? branchCode, string? activityCode, long number, int padding)
    {
        ArgumentNullException.ThrowIfNull(pattern);
        if (branchCode is null || number < 1)
        {
            return null;
        }

        var broken = UnknownTokens(pattern).Count > 0 || (UsesActivity(pattern) && string.IsNullOrEmpty(activityCode));
        return broken ? null : Render(pattern, year, branchCode, activityCode, number, padding);
    }
}
