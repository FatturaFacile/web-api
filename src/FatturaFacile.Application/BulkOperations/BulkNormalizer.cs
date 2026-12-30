// <copyright file="BulkNormalizer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Cleans a cell before it is parsed.</summary>
public static class BulkNormalizer
{
    private static readonly string[] CasedNameFields = ["first_name", "last_name", "city"];

    private static readonly string[] CodeFields = ["country", "country_iso", "currency"];

    /// <summary>Normalizes a cell.</summary>
    /// <param name="field">The field.</param>
    /// <param name="value">The cell.</param>
    /// <param name="enabled">The enabled normalizers.</param>
    /// <param name="country">The country of the row.</param>
    /// <returns>The text, or null when empty.</returns>
    public static string? Normalize(BulkField field, string? value, IReadOnlySet<string> enabled, string country)
    {
        ArgumentNullException.ThrowIfNull(field);
        ArgumentNullException.ThrowIfNull(enabled);
        var text = enabled.Contains("trim") ? value?.Trim() : value;
        return string.IsNullOrEmpty(text) ? null : ByType(field, text, enabled, country);
    }

    [SuppressMessage("Style", "IDE0072:Populate switch", Justification = "Every other type keeps its text.")]
    private static string ByType(BulkField field, string text, IReadOnlySet<string> enabled, string country) =>
        field.Type switch
        {
            BulkFieldType.Text => Plain(field, text, enabled),
            BulkFieldType.Email when enabled.Contains("lowercase_email") => text.ToLower(CultureInfo.InvariantCulture),
            BulkFieldType.Iban when enabled.Contains("iban") => BulkChecksums.Compact(text),
            BulkFieldType.Vat when enabled.Contains("vat") => Vat(text),
            BulkFieldType.FiscalCode when enabled.Contains("fiscal_code") => string.Concat(text.Where(c => !char.IsWhiteSpace(c))).ToUpper(CultureInfo.InvariantCulture),
            BulkFieldType.Phone when enabled.Contains("phone") => Phone(text, country),
            BulkFieldType.PostalCode when enabled.Contains("postal_code") => PostalCode(text, country),
            _ => text,
        };

    private static string Plain(BulkField field, string text, IReadOnlySet<string> enabled)
    {
        if (enabled.Contains("collapse_spaces"))
        {
            var leading = char.IsWhiteSpace(text[0]) ? " " : string.Empty;
            text = leading + string.Join(' ', text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
        }

        if (enabled.Contains("uppercase_codes") && CodeFields.Contains(field.Name, StringComparer.Ordinal))
        {
            text = text.ToUpper(CultureInfo.InvariantCulture);
        }

        // Mixed case input ("McDonald", "De Luca") is a deliberate spelling and stays as it is.
        if (enabled.Contains("title_case_names") && CasedNameFields.Contains(field.Name, StringComparer.Ordinal)
            && (string.Equals(text, text.ToUpper(CultureInfo.InvariantCulture), StringComparison.Ordinal)
                || string.Equals(text, text.ToLower(CultureInfo.InvariantCulture), StringComparison.Ordinal)))
        {
            text = CultureInfo.InvariantCulture.TextInfo.ToTitleCase(text.ToLower(CultureInfo.InvariantCulture));
        }

        return text;
    }

    private static string Vat(string value)
    {
        var compact = BulkChecksums.Compact(value);
        if (compact.StartsWith("CHE", StringComparison.Ordinal) && compact.Length >= 12 && compact.Substring(3, 9).All(char.IsAsciiDigit))
        {
            var formatted = $"CHE-{compact.Substring(3, 3)}.{compact.Substring(6, 3)}.{compact.Substring(9, 3)}";
            var suffix = compact[12..];
            return suffix.Length == 0 ? formatted : formatted + " " + suffix;
        }

        return compact.Length == 11 && compact.All(char.IsAsciiDigit) ? "IT" + compact : compact;
    }

    private static string Phone(string value, string country)
    {
        var digits = new string([.. value.Where(char.IsAsciiDigit)]);
        var international = digits.StartsWith("00", StringComparison.Ordinal) ? "+" + digits[2..] : National(digits, country);
        var prefixed = value[0] == '+' ? "+" + digits : international;
        return digits.Length == 0 ? value : prefixed;
    }

    private static string National(string digits, string country) => country switch
    {
        "IT" => "+39" + digits,
        "CH" => "+41" + digits.TrimStart('0'),
        _ => digits,
    };

    private static string PostalCode(string value, string country)
    {
        var width = country switch
        {
            "IT" => 5,
            "CH" or "LI" => 4,
            _ => 0,
        };
        return value.All(char.IsAsciiDigit) ? value.PadLeft(width, '0') : value;
    }
}
