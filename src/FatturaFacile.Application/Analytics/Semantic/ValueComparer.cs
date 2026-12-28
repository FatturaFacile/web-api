// <copyright file="ValueComparer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Analytics.Semantic;

/// <summary>Compares the values of a column: decimals, days, yes or no, and texts by ordinal; empty values come last.</summary>
internal static class ValueComparer
{
    /// <summary>Compares two values that are not empty.</summary>
    /// <param name="left">The first value.</param>
    /// <param name="right">The second value.</param>
    /// <returns>The sign of the difference.</returns>
    public static int Compare(object left, object right) => left switch
    {
        decimal number => number.CompareTo((decimal)right),
        DateOnly day => day.CompareTo((DateOnly)right),
        bool flag => flag.CompareTo((bool)right),
        _ => string.CompareOrdinal((string)left, (string)right),
    };

    /// <summary>Compares two values for an ordering: empty values are last in both directions.</summary>
    /// <param name="left">The first value.</param>
    /// <param name="right">The second value.</param>
    /// <param name="descending">Whether the ordering is descending.</param>
    /// <returns>The sign of the difference.</returns>
    public static int Order(object? left, object? right, bool descending)
    {
        if (left is null || right is null)
        {
            return (left is null).CompareTo(right is null);
        }

        var result = Compare(left, right);
        return descending ? -Math.Sign(result) : result;
    }
}
