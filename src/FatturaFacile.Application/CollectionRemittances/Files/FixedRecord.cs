// <copyright file="FixedRecord.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Treasury.SddCollections;

namespace FatturaFacile.Application.CollectionRemittances.Files;

/// <summary>The fields of the fixed-width banking records.</summary>
public static class FixedRecord
{
    /// <summary>Writes a value at a 1-based position, cut or padded to the length.</summary>
    /// <param name="record">The record.</param>
    /// <param name="position">The first position.</param>
    /// <param name="length">The length.</param>
    /// <param name="value">The value.</param>
    public static void Put(char[] record, int position, int length, string value)
    {
        ArgumentNullException.ThrowIfNull(record);
        ArgumentNullException.ThrowIfNull(value);
        var cut = value.Length > length ? value[..length] : value.PadRight(length);
        cut.CopyTo(0, record, position - 1, length);
    }

    /// <summary>Gets a blank record.</summary>
    /// <param name="length">The length.</param>
    /// <returns>The record.</returns>
    public static char[] Blank(int length)
    {
        var record = new char[length];
        Array.Fill(record, ' ');
        return record;
    }

    /// <summary>Keeps the digits and pads them with zeros on the left.</summary>
    /// <param name="value">The value.</param>
    /// <param name="length">The length.</param>
    /// <returns>The digits.</returns>
    public static string Digits(string? value, int length)
    {
        var digits = new string([.. (value ?? string.Empty).Where(char.IsAsciiDigit)]);
        return (digits.Length > length ? digits[..length] : digits).PadLeft(length, '0');
    }

    /// <summary>Writes an amount in cents.</summary>
    /// <param name="amount">The amount.</param>
    /// <param name="length">The length.</param>
    /// <returns>The cents, zero padded.</returns>
    public static string Cents(decimal amount, int length) =>
        decimal.Truncate(amount * 100m).ToString(CultureInfo.InvariantCulture).PadLeft(length, '0');

    /// <summary>Transliterates to the upper case banking character set.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The text.</returns>
    public static string Ascii(string value) => Pain008Builder.Clean(value, int.MaxValue).ToUpperInvariant();

    /// <summary>Splits a file into its non empty rows.</summary>
    /// <param name="content">The file.</param>
    /// <returns>The rows.</returns>
    public static IReadOnlyList<string> Rows(string content)
    {
        ArgumentNullException.ThrowIfNull(content);
        return content.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries);
    }
}
