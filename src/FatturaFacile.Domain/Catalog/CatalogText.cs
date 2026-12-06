// <copyright file="CatalogText.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Domain.Catalog;

/// <summary>
/// Normalization of the free text attributes of the catalog entities.
/// </summary>
public static class CatalogText
{
    /// <summary>
    /// Trims a mandatory text and checks its length.
    /// </summary>
    /// <param name="value">The raw value.</param>
    /// <param name="maxLength">The maximum length.</param>
    /// <param name="parameterName">The parameter name reported on failure.</param>
    /// <returns>The trimmed text.</returns>
    /// <exception cref="ArgumentException">The value is null or blank.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The value is longer than <paramref name="maxLength"/>.</exception>
    public static string Required(string? value, int maxLength, string parameterName)
    {
        return string.IsNullOrWhiteSpace(value)
            ? throw new ArgumentException("A value is required.", parameterName)
            : Limit(value.Trim(), maxLength, parameterName);
    }

    /// <summary>
    /// Trims an optional text: a blank value becomes <see langword="null"/>.
    /// </summary>
    /// <param name="value">The raw value.</param>
    /// <param name="maxLength">The maximum length.</param>
    /// <param name="parameterName">The parameter name reported on failure.</param>
    /// <returns>The trimmed text, or <see langword="null"/>.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The value is longer than <paramref name="maxLength"/>.</exception>
    public static string? Optional(string? value, int maxLength, string parameterName) =>
        string.IsNullOrWhiteSpace(value) ? null : Limit(value.Trim(), maxLength, parameterName);

    private static string Limit(string trimmed, int maxLength, string parameterName) =>
        trimmed.Length > maxLength
            ? throw new ArgumentOutOfRangeException(parameterName, trimmed.Length, "The value cannot exceed " + maxLength.ToString(CultureInfo.InvariantCulture) + " characters.")
            : trimmed;
}
