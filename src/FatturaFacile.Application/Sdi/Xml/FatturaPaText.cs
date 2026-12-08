// <copyright file="FatturaPaText.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Xml.Linq;
using FatturaFacile.Application.Sdi.Common;

namespace FatturaFacile.Application.Sdi.Xml;

/// <summary>
/// The formats and the small helpers of the FatturaPA writer.
/// </summary>
public static class FatturaPaText
{
    /// <summary>
    /// An amount with two decimals, rounded half away from zero.
    /// </summary>
    /// <param name="amount">The amount.</param>
    /// <returns>The text.</returns>
    public static string Money(decimal amount) => Math.Round(amount, 2, MidpointRounding.AwayFromZero).ToString("0.00", CultureInfo.InvariantCulture);

    /// <summary>
    /// A date in the schema format.
    /// </summary>
    /// <param name="day">The date.</param>
    /// <returns>The text.</returns>
    public static string Date(DateOnly day) => day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    /// <summary>
    /// Cuts a text to a maximum length.
    /// </summary>
    /// <param name="value">The text.</param>
    /// <param name="length">The maximum length.</param>
    /// <returns>The cut text.</returns>
    public static string Cut(string value, int length)
    {
        ArgumentNullException.ThrowIfNull(value);
        return value.Length <= length ? value : value[..length];
    }

    /// <summary>
    /// An element that is written only when the value is present.
    /// </summary>
    /// <param name="name">The name.</param>
    /// <param name="value">The value.</param>
    /// <returns>The element, or <see langword="null"/>.</returns>
    public static XElement? Optional(string name, string? value) => string.IsNullOrWhiteSpace(value) ? null : new XElement(name, value);

    /// <summary>
    /// A mandatory value of the master data.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <param name="field">The name of the missing datum.</param>
    /// <returns>The same value, known to be present.</returns>
    /// <exception cref="Exceptions.RequestValidationException">The value is missing.</exception>
    public static string Required(string? value, string field) =>
        string.IsNullOrWhiteSpace(value) ? throw SdiErrors.Invoice([$"Missing master data for the FatturaPA file: {field}."]) : value;

    /// <summary>
    /// A fiscal id without the country prefix some records store: the country travels in IdPaese.
    /// </summary>
    /// <param name="value">The identifier.</param>
    /// <returns>The identifier without the prefix, empty when missing.</returns>
    public static string FiscalId(string? value)
    {
        var clean = (value ?? string.Empty).Trim().ToUpperInvariant();
        var prefixed = clean.Length > 2 && clean.Take(2).All(char.IsAsciiLetterUpper) && char.IsAsciiDigit(clean[2]);
        return prefixed ? clean[2..] : clean;
    }
}
