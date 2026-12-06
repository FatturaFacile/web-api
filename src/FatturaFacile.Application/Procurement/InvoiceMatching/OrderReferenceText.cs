// <copyright file="OrderReferenceText.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// Normalizes the texts compared when an invoice is tied to a purchase order.
/// </summary>
public static partial class OrderReferenceText
{
    [GeneratedRegex("[^A-Z0-9]", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex NotAlphanumeric { get; }

    [GeneratedRegex(@"\s+", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Whitespace { get; }

    /// <summary>
    /// Upper-cases a text and removes everything but letters and digits, so "PO-2026/001" and "po 2026 001" compare equal.
    /// </summary>
    /// <param name="value">The text.</param>
    /// <returns>The normalized text.</returns>
    public static string Normalize(string? value) => value is null ? string.Empty : NotAlphanumeric.Replace(value.ToUpperInvariant(), string.Empty);

    /// <summary>
    /// Lower-cases a text and collapses its whitespace.
    /// </summary>
    /// <param name="value">The text.</param>
    /// <returns>The normalized description.</returns>
    public static string Description(string? value) => value is null ? string.Empty : Whitespace.Replace(value.ToLowerInvariant(), " ").Trim();
}
