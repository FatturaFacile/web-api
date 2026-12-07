// <copyright file="Us1099Years.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Ledger.Us1099;

/// <summary>
/// The calendar years of the 1099 requests: the range Laravel accepts (2000 to 2100), the days a year covers and the shared
/// validation rule.
/// </summary>
public static class Us1099Years
{
    /// <summary>
    /// The first accepted year.
    /// </summary>
    public const int MinYear = 2000;

    /// <summary>
    /// The last accepted year.
    /// </summary>
    public const int MaxYear = 2100;

    /// <summary>
    /// Gets the first and the last day of a year.
    /// </summary>
    /// <param name="year">The calendar year.</param>
    /// <returns>The first day (1 January) and the last day (31 December).</returns>
    public static (DateOnly First, DateOnly Last) Bounds(int year) => (new DateOnly(year, 1, 1), new DateOnly(year, 12, 31));

    /// <summary>
    /// Requires a year, when one is given, between 2000 and 2100 (Laravel "integer", "min:2000" and "max:2100").
    /// </summary>
    /// <typeparam name="T">The type of the validated object.</typeparam>
    /// <param name="rule">The rule builder.</param>
    /// <returns>The rule builder, for chaining.</returns>
    public static IRuleBuilderOptions<T, int?> InYearRange<T>(this IRuleBuilder<T, int?> rule)
    {
        ArgumentNullException.ThrowIfNull(rule);
        return rule
            .Must(year => year is null or (>= MinYear and <= MaxYear))
            .WithMessage($"The year field must be between {MinYear} and {MaxYear}.");
    }
}
