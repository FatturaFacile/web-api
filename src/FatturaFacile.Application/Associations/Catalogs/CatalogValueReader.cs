// <copyright file="CatalogValueReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace FatturaFacile.Application.Associations.Catalogs;

/// <summary>Reads a payload value into the type of its field.</summary>
public static class CatalogValueReader
{
    private static readonly TimeSpan PatternTimeout = TimeSpan.FromSeconds(1);

    private static readonly string[] Digits = ["0", "1"];

    /// <summary>Reads a value that is present and not null.</summary>
    /// <typeparam name="T">The entity.</typeparam>
    /// <param name="field">The field.</param>
    /// <param name="value">The payload value.</param>
    /// <param name="result">The typed value.</param>
    /// <returns>The error message, <see langword="null"/> when the value is valid.</returns>
    public static string? Read<T>(CatalogField<T> field, JsonElement value, out object? result)
    {
        ArgumentNullException.ThrowIfNull(field);
        return field.Kind switch
        {
            CatalogFieldKind.Flag => ReadFlag(value, out result),
            CatalogFieldKind.WholeNumber or CatalogFieldKind.Fraction => ReadNumber(field, value, out result),
            CatalogFieldKind.TextList or CatalogFieldKind.IdList => ReadList(field, value, out result),
            CatalogFieldKind.Text or CatalogFieldKind.Date or CatalogFieldKind.Moment => ReadText(field, value, out result),
            CatalogFieldKind.Reference or CatalogFieldKind.Secret => ReadText(field, value, out result),
            _ => ReadText(field, value, out result),
        };
    }

    private static string Invalid(string name) => $"The {name} field is not valid.";

    private static bool Matches(string? pattern, string text) =>
        pattern is null || Regex.IsMatch(text, pattern, RegexOptions.CultureInvariant, PatternTimeout);

    private static string? RawText(JsonElement value)
    {
        var number = value.ValueKind == JsonValueKind.Number ? value.GetRawText() : null;
        return value.ValueKind == JsonValueKind.String ? value.GetString() : number;
    }

    private static string? ReadFlag(JsonElement value, out object? result)
    {
        result = null;
        if (value.ValueKind is JsonValueKind.True or JsonValueKind.False)
        {
            result = value.GetBoolean();
        }
        else if (RawText(value) is { } text && Digits.Contains(text, StringComparer.Ordinal))
        {
            result = string.Equals(text, Digits[1], StringComparison.Ordinal);
        }

        return result is null ? "The field must be true or false." : null;
    }

    private static string? ReadNumber<T>(CatalogField<T> field, JsonElement value, out object? result)
    {
        result = null;
        var whole = field.Kind == CatalogFieldKind.WholeNumber;
        if (!TryReadDecimal(field.Pattern, value, out var number) || (whole && !IsWhole(number)))
        {
            return Invalid(field.Name);
        }

        if (IsOutOfRange(field, number))
        {
            return $"The {field.Name} field is out of range.";
        }

        result = whole ? (object)(int)number : number;
        return null;
    }

    private static bool TryReadDecimal(string? pattern, JsonElement value, out decimal number)
    {
        number = 0m;
        return RawText(value) is { } text
            && Matches(pattern, text)
            && decimal.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out number);
    }

    private static bool IsWhole(decimal number) => decimal.Truncate(number) == number && number is >= int.MinValue and <= int.MaxValue;

    private static bool IsOutOfRange<T>(CatalogField<T> field, decimal number) =>
        number < field.Min || number > field.Max || (field.AboveMin && number <= field.Min);

    private static string? ReadList<T>(CatalogField<T> field, JsonElement value, out object? result)
    {
        result = null;
        if (value.ValueKind != JsonValueKind.Array || !Enumerable.Range(0, value.GetArrayLength()).All(i => IsItem(field, value[i])))
        {
            return Invalid(field.Name);
        }

        result = value.GetRawText();
        return null;
    }

    private static bool IsItem<T>(CatalogField<T> field, JsonElement item)
    {
        if (item.ValueKind != JsonValueKind.String)
        {
            return false;
        }

        var text = item.GetString()!;
        return field.Kind == CatalogFieldKind.IdList ? Guid.TryParse(text, out _) : text.Length <= (field.MaxLength ?? int.MaxValue);
    }

    private static string? ReadText<T>(CatalogField<T> field, JsonElement value, out object? result)
    {
        result = null;
        if (value.ValueKind != JsonValueKind.String)
        {
            return Invalid(field.Name);
        }

        var text = value.GetString()!;
        if (text.Length > (field.MaxLength ?? int.MaxValue))
        {
            return string.Create(CultureInfo.InvariantCulture, $"The {field.Name} field may not be longer than {field.MaxLength} characters.");
        }

        result = Parse(field, text);
        return result is null ? Invalid(field.Name) : null;
    }

    private static object? Parse<T>(CatalogField<T> field, string text)
    {
        if (field.Kind == CatalogFieldKind.Reference)
        {
            return Guid.TryParse(text, out var id) ? id : null;
        }

        if (field.Kind == CatalogFieldKind.Date)
        {
            return DateOnly.TryParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var day) ? day : null;
        }

        if (field.Kind == CatalogFieldKind.Moment)
        {
            return DateTimeOffset.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var moment) ? moment.UtcDateTime : null;
        }

        var accepted = Matches(field.Pattern, text) && field.Allowed?.Contains(text, StringComparer.Ordinal) != false;
        return accepted ? text : null;
    }
}
