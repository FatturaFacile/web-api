// <copyright file="DiscountModes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.RegularExpressions;

namespace FatturaFacile.Domain.Catalog;

/// <summary>
/// The discount modes of a price-list item and the evaluation of its discount cascade ("10+5").
/// </summary>
public static partial class DiscountModes
{
    /// <summary>
    /// The discounts apply one after the other on the remaining price.
    /// </summary>
    public const string Multiplicative = "MULTIPLICATIVE";

    /// <summary>
    /// The discounts are summed into one percentage.
    /// </summary>
    public const string Additive = "ADDITIVE";

    /// <summary>
    /// The maximum length of a cascade.
    /// </summary>
    public const int CascadeMaxLength = 120;

    /// <summary>
    /// Gets every supported mode.
    /// </summary>
    public static IReadOnlyList<string> All { get; } = [Multiplicative, Additive];

    [GeneratedRegex(@"^\s*\d+(\.\d+)?(\s*\+\s*\d+(\.\d+)?)*\s*$", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex CascadePattern { get; }

    /// <summary>
    /// Determines whether a mode is supported.
    /// </summary>
    /// <param name="mode">The mode.</param>
    /// <returns><see langword="true"/> when supported.</returns>
    public static bool IsValid(string? mode) => mode is not null && All.Contains(mode, StringComparer.Ordinal);

    /// <summary>
    /// Determines whether a text is a well-formed cascade: numbers separated by "+".
    /// </summary>
    /// <param name="cascade">The cascade.</param>
    /// <returns><see langword="true"/> when well formed.</returns>
    public static bool IsValidCascade(string? cascade) => TryParseSteps(cascade, out _);

    /// <summary>
    /// Applies a cascade to a price; the result never drops below zero.
    /// </summary>
    /// <param name="price">The price.</param>
    /// <param name="cascade">The cascade, or <see langword="null"/> for no discount.</param>
    /// <param name="mode">The discount mode.</param>
    /// <returns>The discounted price.</returns>
    public static decimal Apply(decimal price, string? cascade, string mode)
    {
        if (!TryParseSteps(cascade, out var steps))
        {
            return price;
        }

        var discounted = string.Equals(mode, Additive, StringComparison.Ordinal)
            ? price * (1m - (steps.Sum() / 100m))
            : steps.Aggregate(price, (current, step) => current * (1m - (step / 100m)));
        return Math.Max(0m, discounted);
    }

    private static bool TryParseSteps(string? cascade, out List<decimal> steps)
    {
        steps = [];
        if (cascade is null || !CascadePattern.IsMatch(cascade))
        {
            return false;
        }

        foreach (var part in cascade.Split('+', StringSplitOptions.TrimEntries))
        {
            if (!decimal.TryParse(part, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var step))
            {
                return false;
            }

            steps.Add(step);
        }

        return true;
    }
}
