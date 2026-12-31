// <copyright file="FormulaValues.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.CustomFields.Formula;

/// <summary>The loose coercions of formula values: null counts as 0, text that is a number counts as that number.</summary>
public static class FormulaValues
{
    private const int Decimals = 6;
    private const double LargestWhole = 1e15;

    /// <summary>Reads a number out of a value.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The number; 0 when the value is not one.</returns>
    public static double ToNumber(object? value) => value switch
    {
        bool flag => flag ? 1d : 0d,
        _ => TryNumber(value, out var number) ? number : 0d,
    };

    /// <summary>Tells whether a value counts as true.</summary>
    /// <param name="value">The value.</param>
    /// <returns><see langword="false"/> for null, false, 0, "" and "0".</returns>
    public static bool IsTruthy(object? value) => value switch
    {
        null => false,
        bool flag => flag,
        string text => text.Length > 0 && !string.Equals(text, "0", StringComparison.Ordinal),
        _ => !TryNumber(value, out var number) || Math.Abs(number) > 0d,
    };

    /// <summary>Writes a value as text.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The text; empty for null and structures.</returns>
    public static string ToText(object? value) => value switch
    {
        string text => text,
        bool flag => flag ? "1" : string.Empty,
        double number => number.ToString(CultureInfo.InvariantCulture),
        long number => number.ToString(CultureInfo.InvariantCulture),
        _ => string.Empty,
    };

    /// <summary>Reads a dotted path out of the context.</summary>
    /// <param name="context">The context.</param>
    /// <param name="path">The path, for example "custom.discount".</param>
    /// <returns>The value, or <see langword="null"/> when missing or not a scalar.</returns>
    public static object? Lookup(IReadOnlyDictionary<string, object?> context, string path)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(path);
        object? value = context;
        foreach (var segment in path.Split('.'))
        {
            if (value is not IReadOnlyDictionary<string, object?> map || !map.TryGetValue(segment, out value))
            {
                return null;
            }
        }

        return value is string or bool or double or long ? value : null;
    }

    /// <summary>Applies a binary operator.</summary>
    /// <param name="op">The operator.</param>
    /// <param name="left">The left value.</param>
    /// <param name="right">The right value.</param>
    /// <returns>The result; <see langword="null"/> for a division by zero.</returns>
    /// <exception cref="FormulaException">The operator is unknown.</exception>
    public static object? Apply(string op, object? left, object? right) => op switch
    {
        "+" => ToNumber(left) + ToNumber(right),
        "-" => ToNumber(left) - ToNumber(right),
        "*" => ToNumber(left) * ToNumber(right),
        "/" => ToNumber(right) is var divisor && Math.Abs(divisor) > 0d ? ToNumber(left) / divisor : null,
        "%" => ToNumber(right) is var modulus && Math.Abs(modulus) > 0d ? ToNumber(left) % modulus : null,
        "==" => AreEqual(left, right),
        "!=" => !AreEqual(left, right),
        "<" => Compare(left, right) < 0,
        "<=" => Compare(left, right) <= 0,
        ">" => Compare(left, right) > 0,
        ">=" => Compare(left, right) >= 0,
        _ => throw new FormulaException("bad_operator"),
    };

    /// <summary>Rounds a result to six decimals and turns whole numbers into integers.</summary>
    /// <param name="value">The raw result.</param>
    /// <returns>The result to answer.</returns>
    public static object? Normalize(object? value)
    {
        if (value is not double number)
        {
            return value is string or bool or long ? value : null;
        }

        if (!double.IsFinite(number))
        {
            return null;
        }

        var rounded = Math.Round(number, Decimals, MidpointRounding.AwayFromZero);
        // The cast to object keeps the long: otherwise the conditional expression widens it back to a double
        return Math.Abs(rounded - Math.Truncate(rounded)) <= 0d && Math.Abs(rounded) < LargestWhole
            ? (object)(long)rounded
            : rounded;
    }

    private static bool TryNumber(object? value, out double number)
    {
        switch (value)
        {
            case double d:
                number = d;
                return true;
            case long l:
                number = l;
                return true;
            case string text:
                return double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out number) && double.IsFinite(number);
            default:
                number = 0d;
                return false;
        }
    }

    private static bool AreEqual(object? left, object? right)
    {
        if (TryNumber(left, out var a) && TryNumber(right, out var b))
        {
            return Math.Abs(a - b) <= 0d;
        }

        var sameText = string.Equals(ToText(left), ToText(right), StringComparison.Ordinal);
        return left is null || right is null ? left is null && right is null : sameText;
    }

    private static int Compare(object? left, object? right) =>
        TryNumber(left, out var a) && TryNumber(right, out var b) ? a.CompareTo(b) : string.CompareOrdinal(ToText(left), ToText(right));
}
