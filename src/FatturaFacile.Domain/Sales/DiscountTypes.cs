// <copyright file="DiscountTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Sales;

/// <summary>
/// The kinds of a <see cref="DiscountPolicy"/> header discount.
/// </summary>
public static class DiscountTypes
{
    /// <summary>
    /// A percentage of the unit price.
    /// </summary>
    public const string Percentage = "percentage";

    /// <summary>
    /// A fixed amount taken from every unit.
    /// </summary>
    public const string FixedAmount = "fixed_amount";

    /// <summary>
    /// Gets every valid discount type.
    /// </summary>
    public static IReadOnlyList<string> All { get; } = [Percentage, FixedAmount];

    /// <summary>
    /// Determines whether a value is a discount type.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> when the value is a valid type.</returns>
    public static bool IsValid(string? value) => value is not null && All.Contains(value, StringComparer.Ordinal);
}
