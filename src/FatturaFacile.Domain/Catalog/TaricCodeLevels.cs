// <copyright file="TaricCodeLevels.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;

namespace FatturaFacile.Domain.Catalog;

/// <summary>
/// The levels of a customs tariff code: 6-digit harmonized system, 8-digit combined nomenclature, 10-digit TARIC.
/// </summary>
public static partial class TaricCodeLevels
{
    /// <summary>
    /// Harmonized system, 6 digits.
    /// </summary>
    public const string Hs6 = "HS6";

    /// <summary>
    /// Combined nomenclature, 8 digits.
    /// </summary>
    public const string Cn8 = "CN8";

    /// <summary>
    /// TARIC, 10 digits.
    /// </summary>
    public const string Taric10 = "TARIC10";

    /// <summary>
    /// Gets every supported level.
    /// </summary>
    public static IReadOnlyList<string> All { get; } = [Hs6, Cn8, Taric10];

    [GeneratedRegex(@"\A[0-9]{6}([0-9]{2}([0-9]{2})?)?\z", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex CodePattern { get; }

    [GeneratedRegex(@"\A[0-9]{2}\z", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex ChapterPattern { get; }

    /// <summary>
    /// Determines whether a level is supported.
    /// </summary>
    /// <param name="level">The level.</param>
    /// <returns><see langword="true"/> when supported.</returns>
    public static bool IsValid(string? level) => level is not null && All.Contains(level, StringComparer.Ordinal);

    /// <summary>
    /// Determines whether a code has 6, 8 or 10 digits.
    /// </summary>
    /// <param name="code">The code.</param>
    /// <returns><see langword="true"/> when well formed.</returns>
    public static bool IsValidCode(string? code) => code is not null && CodePattern.IsMatch(code);

    /// <summary>
    /// Determines whether a chapter has exactly two digits.
    /// </summary>
    /// <param name="chapter">The chapter.</param>
    /// <returns><see langword="true"/> when well formed.</returns>
    public static bool IsValidChapter(string? chapter) => chapter is not null && ChapterPattern.IsMatch(chapter);

    /// <summary>
    /// Gets the level a well-formed code belongs to.
    /// </summary>
    /// <param name="code">The code (6, 8 or 10 digits).</param>
    /// <returns>The level.</returns>
    /// <exception cref="ArgumentException">The code is malformed.</exception>
    public static string ForCode(string code)
    {
        ArgumentNullException.ThrowIfNull(code);
        return !IsValidCode(code)
            ? throw new ArgumentException("A tariff code has 6, 8 or 10 digits.", nameof(code))
            : code.Length switch
            {
                6 => Hs6,
                8 => Cn8,
                _ => Taric10,
            };
    }
}
