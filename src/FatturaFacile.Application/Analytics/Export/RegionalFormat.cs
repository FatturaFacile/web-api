// <copyright file="RegionalFormat.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Analytics.Semantic;

namespace FatturaFacile.Application.Analytics.Export;

/// <summary>The number and date formats of a regional locale.</summary>
/// <param name="Locale">The locale.</param>
public sealed record RegionalFormat(string Locale)
{
    /// <summary>Gets the delimiter of CSV files.</summary>
    public char Delimiter => IsEnglish ? ',' : ';';

    private bool IsEnglish => string.Equals(Locale, "en", StringComparison.Ordinal);

    private bool IsItalian => string.Equals(Locale, "it-IT", StringComparison.Ordinal);

    /// <summary>Writes a value of a column.</summary>
    /// <param name="value">The raw value.</param>
    /// <param name="column">The column.</param>
    /// <param name="yes">The word for true.</param>
    /// <param name="no">The word for false.</param>
    /// <returns>The text.</returns>
    public string Text(object? value, ExportColumn column, string yes, string no)
    {
        ArgumentNullException.ThrowIfNull(column);
        if (value is null)
        {
            return string.Empty;
        }

        if (value is bool flag)
        {
            return flag ? yes : no;
        }

        var text = Convert.ToString(value, CultureInfo.InvariantCulture) ?? string.Empty;
        if (column.IsNumber && decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out var number))
        {
            return Grouped(number, text) + (string.Equals(column.Unit, MeasureUnits.Percent, StringComparison.Ordinal) ? " %" : string.Empty);
        }

        if (string.Equals(column.Type, SemanticFieldTypes.Date, StringComparison.Ordinal)
            && DateOnly.TryParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var day))
        {
            var pattern = "dd'.'MM'.'yyyy";
            if (IsItalian)
            {
                pattern = "dd'/'MM'/'yyyy";
            }
            else if (IsEnglish)
            {
                pattern = "yyyy-MM-dd";
            }

            return day.ToString(pattern, CultureInfo.InvariantCulture);
        }

        return text;
    }

    private string Grouped(decimal number, string raw)
    {
        var point = raw.IndexOf('.', StringComparison.Ordinal);
        var decimals = point < 0 ? 0 : raw.Length - point - 1;
        var (group, separator) = ("'", ".");
        if (IsItalian)
        {
            (group, separator) = (".", ",");
        }
        else if (IsEnglish)
        {
            group = ",";
        }

        var format = new NumberFormatInfo { NumberGroupSeparator = group, NumberDecimalSeparator = separator };
        return number.ToString("N" + decimals.ToString(CultureInfo.InvariantCulture), format);
    }
}
