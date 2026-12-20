// <copyright file="PrintValueFormat.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>Formats the values a document prints: Swiss style amounts and dates.</summary>
public static class PrintValueFormat
{
    /// <summary>Formats an amount with two decimals and an apostrophe between the thousands.</summary>
    /// <param name="amount">The amount.</param>
    /// <returns>The text.</returns>
    public static string Money(decimal amount) => amount.ToString("#,##0.00", CultureInfo.InvariantCulture).Replace(',', '\'');

    /// <summary>Reads an amount written by <see cref="Money"/>.</summary>
    /// <param name="text">The text, for example 1'234.50.</param>
    /// <param name="amount">The amount when the text is one.</param>
    /// <returns><see langword="true"/> when the text is an amount.</returns>
    public static bool TryParseMoney(string? text, out decimal amount)
    {
        amount = 0m;
        return text is not null && decimal.TryParse(text.Replace("'", string.Empty, StringComparison.Ordinal), NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out amount);
    }

    /// <summary>Formats a quantity without trailing zeros.</summary>
    /// <param name="value">The quantity.</param>
    /// <returns>The text.</returns>
    public static string Quantity(decimal value) => value.ToString("0.####", CultureInfo.InvariantCulture);

    /// <summary>Formats a date as dd.MM.yyyy.</summary>
    /// <param name="day">The date.</param>
    /// <returns>The text, empty when there is no date.</returns>
    public static string Date(DateOnly? day) => day?.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture) ?? string.Empty;

    /// <summary>Formats a point in time as dd.MM.yyyy HH:mm.</summary>
    /// <param name="instant">The point in time.</param>
    /// <returns>The text, empty when there is none.</returns>
    public static string Moment(DateTime? instant) => instant?.ToString("dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture) ?? string.Empty;
}
