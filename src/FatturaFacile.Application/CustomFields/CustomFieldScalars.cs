// <copyright file="CustomFieldScalars.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;

namespace FatturaFacile.Application.CustomFields;

/// <summary>
/// The shapes a value of a record takes in memory: text, whole number, decimal number, boolean or list of texts.
/// </summary>
public static class CustomFieldScalars
{
    private const double LargestWhole = 1e15;

    /// <summary>Reads a JSON value; texts are trimmed, objects are no value.</summary>
    /// <param name="value">The JSON.</param>
    /// <returns>The value, or <see langword="null"/>.</returns>
    public static object? FromJson(JsonElement value) => value.ValueKind switch
    {
        JsonValueKind.String => value.GetString()!.Trim(),
        JsonValueKind.Number => Whole(value.GetDouble()),
        JsonValueKind.True => true,
        JsonValueKind.False => false,
        JsonValueKind.Array => Items(value),
        JsonValueKind.Undefined or JsonValueKind.Object or JsonValueKind.Null => null,
        _ => null,
    };

    /// <summary>Turns a number without decimals into a whole number.</summary>
    /// <param name="number">The number.</param>
    /// <returns>A <see cref="long"/> or the number itself.</returns>
    public static object Whole(double number)
    {
        // The cast to object keeps the long: otherwise the conditional expression widens it back to a double
        return Math.Abs(number - Math.Truncate(number)) <= 0d && Math.Abs(number) < LargestWhole
            ? (object)(long)number
            : number;
    }

    /// <summary>Tells whether a value counts as not given.</summary>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> for null, an empty text and an empty list.</returns>
    public static bool IsEmpty(object? value) => value switch
    {
        null => true,
        string text => text.Length == 0,
        IReadOnlyList<object?> list => list.Count == 0,
        _ => false,
    };

    /// <summary>Writes a scalar as text.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The text; booleans are "true" and "false".</returns>
    public static string Text(object? value) => value switch
    {
        null => string.Empty,
        string text => text,
        bool flag => flag ? "true" : "false",
        IFormattable number => number.ToString(format: null, CultureInfo.InvariantCulture),
        _ => string.Empty,
    };

    /// <summary>Reads a finite number out of a number or a numeric text.</summary>
    /// <param name="value">The value.</param>
    /// <param name="number">The number.</param>
    /// <returns><see langword="true"/> when it is one.</returns>
    public static bool TryNumber(object? value, out double number)
    {
        number = 0d;
        return IsNumberOrText(value)
            && double.TryParse(Text(value), NumberStyles.Float, CultureInfo.InvariantCulture, out number)
            && double.IsFinite(number);
    }

    private static bool IsNumberOrText(object? value) => value switch
    {
        string or long or double => true,
        int or decimal => true,
        _ => false,
    };

    private static List<object?> Items(JsonElement value)
    {
        var items = new List<object?>(value.GetArrayLength());
        for (var index = 0; index < value.GetArrayLength(); index++)
        {
            items.Add(FromJson(value[index]));
        }

        return items;
    }
}
