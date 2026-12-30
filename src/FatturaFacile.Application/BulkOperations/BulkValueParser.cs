// <copyright file="BulkValueParser.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Net.Mail;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Parses a cell into the canonical invariant text of a field value.</summary>
public static class BulkValueParser
{
    private const int FirstExcelSerial = 10000;

    private const int LastExcelSerial = 80000;

    private static readonly string[] TrueWords = ["1", "true", "yes", "y", "si", "sì", "s", "ja", "j", "oui", "o", "vero", "x"];

    private static readonly string[] FalseWords = ["0", "false", "no", "n", "nein", "non", "falso", "f"];

    private static readonly string[] DateFormats = ["yyyy-MM-dd", "dd.MM.yyyy", "dd/MM/yyyy", "dd-MM-yyyy", "yyyy/MM/dd", "yyyy-MM-dd HH:mm:ss", "yyyy-MM-dd'T'HH:mm:ss"];

    /// <summary>Parses a filled cell.</summary>
    /// <param name="field">The field.</param>
    /// <param name="value">The text.</param>
    /// <returns>The value or the error.</returns>
    public static BulkParsedValue Parse(BulkField field, string value)
    {
        ArgumentNullException.ThrowIfNull(field);
        ArgumentNullException.ThrowIfNull(value);
        return field.MaxLength is { } max && field.Type != BulkFieldType.Lookup && value.Length > max
            ? Fail("too_long", ("max", max.ToString(CultureInfo.InvariantCulture)))
            : ParseTyped(field, value);
    }

    /// <summary>Reads a number written with a comma or a dot and optional thousands separators.</summary>
    /// <param name="value">The text.</param>
    /// <returns>The number, or null.</returns>
    public static decimal? ParseNumber(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        var text = new string([.. value.Where(c => c is not ('\'' or '’' or ' ' or '\u00A0'))]);
        var comma = text.AsSpan().LastIndexOf(',');
        var dot = text.AsSpan().LastIndexOf('.');
        if (comma >= 0 && dot >= 0)
        {
            var separator = comma > dot ? ',' : '.';
            text = text.Replace(separator == ',' ? "." : ",", string.Empty, StringComparison.Ordinal).Replace(separator, '.');
        }
        else if (comma >= 0)
        {
            // "1,234,567" groups thousands, "12,5" is a decimal comma.
            text = text.AsSpan().IndexOf(',') != comma ? text.Replace(",", string.Empty, StringComparison.Ordinal) : text.Replace(',', '.');
        }
        else if (text.AsSpan().IndexOf('.') != dot)
        {
            text = text.Replace(".", string.Empty, StringComparison.Ordinal);
        }

        return decimal.TryParse(text, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var number) ? number : null;
    }

    [SuppressMessage("Style", "IDE0072:Populate switch", Justification = "Every other type keeps its text.")]
    private static BulkParsedValue ParseTyped(BulkField field, string value) =>
        field.Type switch
        {
            BulkFieldType.WholeNumber => Number(field, value, integer: true),
            BulkFieldType.Number => Number(field, value, integer: false),
            BulkFieldType.Flag => Flag(value),
            BulkFieldType.Date => Date(value),
            BulkFieldType.Choice => Choice(field, value),
            BulkFieldType.Email => IsEmail(value) ? new BulkParsedValue(value) : Fail("invalid_email"),
            _ => new BulkParsedValue(value),
        };

    private static BulkParsedValue Fail(string code, params (string Name, string Value)[] parameters) =>
        new(Value: null, code, parameters.ToDictionary(p => p.Name, p => p.Value, StringComparer.Ordinal));

    private static bool IsEmail(string value) =>
        MailAddress.TryCreate(value, out var address) && string.Equals(address.Address, value, StringComparison.Ordinal) && address.Host.Contains('.', StringComparison.Ordinal);

    private static BulkParsedValue Number(BulkField field, string value, bool integer)
    {
        var number = ParseNumber(value);
        if (number is null || (integer && number != Math.Floor(number.Value)))
        {
            return Fail("invalid_number");
        }

        if (number < field.Min || number > field.Max || Math.Abs(number.Value) > 1_000_000_000_000m)
        {
            return Fail(
                "out_of_range",
                ("min", field.Min?.ToString(CultureInfo.InvariantCulture) ?? string.Empty),
                ("max", field.Max?.ToString(CultureInfo.InvariantCulture) ?? string.Empty));
        }

        var canonical = integer ? decimal.Truncate(number.Value) : number.Value;
        return new BulkParsedValue(canonical.ToString("0.############", CultureInfo.InvariantCulture));
    }

    private static BulkParsedValue Flag(string value)
    {
        var word = value.Trim();
        var negative = FalseWords.Contains(word, StringComparer.OrdinalIgnoreCase) ? new BulkParsedValue("false") : Fail("invalid_boolean");
        return TrueWords.Contains(word, StringComparer.OrdinalIgnoreCase) ? new BulkParsedValue("true") : negative;
    }

    private static BulkParsedValue Date(string value)
    {
        var text = value.Trim();
        if (DateTime.TryParseExact(text, DateFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
        {
            return new BulkParsedValue(date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
        }

        // Spreadsheets store typed dates as serial numbers.
        return int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out var serial) && serial is >= FirstExcelSerial and <= LastExcelSerial
            ? new BulkParsedValue(DateTime.FromOADate(serial).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture))
            : Fail("invalid_date");
    }

    private static BulkParsedValue Choice(BulkField field, string value)
    {
        var accepted = field.AcceptedValues.FirstOrDefault(v => string.Equals(v, value.Trim(), StringComparison.OrdinalIgnoreCase));
        return accepted is null ? Fail("invalid_enum", ("values", string.Join(", ", field.AcceptedValues))) : new BulkParsedValue(accepted);
    }
}
