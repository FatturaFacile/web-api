// <copyright file="MigrationValues.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.DataMigration;

/// <summary>Reads numbers and dates of source files. A value that cannot be read is never turned into zero.</summary>
public static class MigrationValues
{
    /// <summary>The largest amount a row may carry.</summary>
    public const decimal MaxAmount = 999_999_999_999m;

    /// <summary>Reads an amount.</summary>
    /// <param name="value">The text.</param>
    /// <param name="transformations">The separators of the file.</param>
    /// <returns>The amount, or null.</returns>
    public static decimal? ParseAmount(string value, MigrationTransformations transformations)
    {
        ArgumentNullException.ThrowIfNull(value);
        ArgumentNullException.ThrowIfNull(transformations);
        var text = new string([.. value.Where(c => c is not ('\'' or '’' or ' ' or '\u00A0'))]);
        var comma = text.AsSpan().LastIndexOf(',');
        var dot = text.AsSpan().LastIndexOf('.');
        if (comma >= 0 && dot >= 0)
        {
            var mark = comma > dot ? ',' : '.';
            text = text.Replace(mark == ',' ? "." : ",", string.Empty, StringComparison.Ordinal).Replace(mark, '.');
        }
        else if (comma >= 0 || dot >= 0)
        {
            var mark = comma >= 0 ? ',' : '.';
            var last = Math.Max(comma, dot);

            // One separator followed by three digits groups thousands only when the file says so.
            var groups = text.IndexOf(mark, StringComparison.Ordinal) != last
                || (text.Length - last == 4 && transformations.ThousandSeparator.Length == 1 && transformations.ThousandSeparator[0] == mark);
            text = groups ? text.Replace(mark.ToString(), string.Empty, StringComparison.Ordinal) : text.Replace(mark, '.');
        }

        return decimal.TryParse(text, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var number)
            && Math.Abs(number) <= MaxAmount
                ? number
                : null;
    }

    /// <summary>Reads a date.</summary>
    /// <param name="value">The text.</param>
    /// <param name="preferred">The format of the file, in PHP notation.</param>
    /// <returns>The date, or null.</returns>
    public static DateOnly? ParseDate(string value, string preferred)
    {
        ArgumentNullException.ThrowIfNull(value);
        string[] formats = [Format(preferred), "yyyy-MM-dd", "d/M/yyyy", "d.M.yyyy", "yyyy/MM/dd"];
        return DateOnly.TryParseExact(value.Trim(), formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date) && date.Year is >= 1900 and <= 2200
            ? date
            : null;
    }

    private static string Format(string? php) => php switch
    {
        "d.m.Y" => "dd.MM.yyyy",
        "d/m/Y" => "dd/MM/yyyy",
        "m/d/Y" => "MM/dd/yyyy",
        "d-m-Y" => "dd-MM-yyyy",
        _ => "yyyy-MM-dd",
    };
}
