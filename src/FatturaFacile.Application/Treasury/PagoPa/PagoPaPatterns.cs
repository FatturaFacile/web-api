// <copyright file="PagoPaPatterns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;

namespace FatturaFacile.Application.Treasury.PagoPa;

/// <summary>
/// The formats the pagoPA notice form checks.
/// </summary>
public static partial class PagoPaPatterns
{
    [GeneratedRegex(@"^[0-9]{11}\z", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex ElevenDigitsPattern { get; }

    /// <summary>Tells whether a value is made of exactly eleven digits, as the fiscal code of a creditor is.</summary>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> when it is.</returns>
    public static bool IsElevenDigits(string value) => ElevenDigitsPattern.IsMatch(value ?? string.Empty);

    /// <summary>Tells whether a value is made of letters and digits only.</summary>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> when it is.</returns>
    public static bool IsAlphanumeric(string value) => (value ?? string.Empty).All(char.IsAsciiLetterOrDigit);
}
