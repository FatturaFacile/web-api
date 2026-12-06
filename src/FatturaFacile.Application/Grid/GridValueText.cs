// <copyright file="GridValueText.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.Grid;

/// <summary>
/// Converts between the text of the query string and the typed values of grid columns, culture-invariantly.
/// </summary>
public static class GridValueText
{
    /// <summary>
    /// Formats a column value as sent to the clients: booleans as "1"/"0", dates as ISO text, numbers without
    /// trailing zeros, enums by name.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns>The text, or <see langword="null"/> for a null value.</returns>
    public static string? Format(object? value) => value switch
    {
        null => null,
        string text => text,
        bool flag => flag ? "1" : "0",
        Enum member => member.ToString(),
        DateTime instant => instant.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture),
        DateTimeOffset instant => instant.UtcDateTime.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture),
        DateOnly date => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
        decimal number => number.ToString("0.############################", CultureInfo.InvariantCulture),
        double number => number.ToString("R", CultureInfo.InvariantCulture),
        float number => number.ToString("R", CultureInfo.InvariantCulture),
        Guid id => id.ToString("D"),
        IFormattable formattable => formattable.ToString(format: null, CultureInfo.InvariantCulture),
        _ => value.ToString(),
    };

    /// <summary>
    /// Converts the text of a filter value to the type of a column.
    /// </summary>
    /// <param name="text">The text.</param>
    /// <param name="type">The non-nullable column type.</param>
    /// <param name="value">The converted value, when the text is valid for the type.</param>
    /// <returns><see langword="true"/> when the text converts; a value that does not convert matches no row.</returns>
    public static bool TryConvert(string text, Type type, out object? value)
    {
        ArgumentNullException.ThrowIfNull(text);
        ArgumentNullException.ThrowIfNull(type);
        value = null;

        if (type == typeof(string))
        {
            value = text;
            return true;
        }

        if (type.IsEnum)
        {
            var parsed = Enum.TryParse(type, text, ignoreCase: true, out var member) && Enum.IsDefined(type, member);
            value = parsed ? member : null;
            return parsed;
        }

        value = type switch
        {
            _ when type == typeof(bool) => ParseBoolean(text),
            _ when type == typeof(Guid) => Guid.TryParse(text, out var id) ? id : null,
            _ when type == typeof(int) => int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var number) ? number : null,
            _ when type == typeof(long) => long.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var number) ? number : null,
            _ when type == typeof(short) => short.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var number) ? number : null,
            _ when type == typeof(decimal) => decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out var number) ? number : null,
            _ when type == typeof(double) => double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var number) ? number : null,
            _ when type == typeof(DateOnly) => DateOnly.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date) ? date : null,
            _ when type == typeof(DateTime) => DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out var instant) ? instant : null,
            _ => null,
        };

        return value is not null;
    }

    /// <summary>
    /// Compares two values naturally: empty cells last, numbers numerically, text case-insensitively.
    /// </summary>
    /// <param name="left">The left value.</param>
    /// <param name="right">The right value.</param>
    /// <returns>A negative number, zero or a positive number.</returns>
    public static int Compare(string? left, string? right) =>
        left is null || right is null ? CompareEmptiness(left, right) : CompareText(left, right);

    private static int CompareEmptiness(string? left, string? right) =>
        (left is null ? 1 : 0).CompareTo(right is null ? 1 : 0);

    private static int CompareText(string left, string right) =>
        decimal.TryParse(left, NumberStyles.Number, CultureInfo.InvariantCulture, out var leftNumber)
        && decimal.TryParse(right, NumberStyles.Number, CultureInfo.InvariantCulture, out var rightNumber)
            ? leftNumber.CompareTo(rightNumber)
            : string.Compare(left, right, StringComparison.OrdinalIgnoreCase);

    private static object? ParseBoolean(string text) => text.Trim().ToUpperInvariant() switch
    {
        "TRUE" or "1" => true,
        "FALSE" or "0" => false,
        _ => null,
    };
}
