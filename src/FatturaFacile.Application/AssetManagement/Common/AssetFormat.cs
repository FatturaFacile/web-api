// <copyright file="AssetFormat.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;

namespace FatturaFacile.Application.AssetManagement.Common;

/// <summary>The decimal strings and JSON objects of the asset management responses (Laravel "decimal:2" casts and array casts).</summary>
public static class AssetFormat
{
    /// <summary>Rounds an amount to cents, away from zero.</summary>
    /// <param name="value">The amount.</param>
    /// <returns>The rounded amount.</returns>
    public static decimal Round2(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);

    /// <summary>Writes an amount with two decimals.</summary>
    /// <param name="value">The amount.</param>
    /// <returns>The decimal string.</returns>
    public static string Money(decimal value) => Round2(value).ToString("0.00", CultureInfo.InvariantCulture);

    /// <summary>Writes an optional amount with two decimals.</summary>
    /// <param name="value">The amount.</param>
    /// <returns>The decimal string, or <see langword="null"/>.</returns>
    public static string? OptionalMoney(decimal? value) => value is { } amount ? Money(amount) : null;

    /// <summary>Writes a rate with the given number of decimals.</summary>
    /// <param name="value">The rate.</param>
    /// <param name="decimals">The decimals.</param>
    /// <returns>The decimal string.</returns>
    public static string Rate(decimal value, int decimals) =>
        Math.Round(value, decimals, MidpointRounding.AwayFromZero).ToString("F" + decimals.ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);

    /// <summary>Writes an optional rate with the given number of decimals.</summary>
    /// <param name="value">The rate.</param>
    /// <param name="decimals">The decimals.</param>
    /// <returns>The decimal string, or <see langword="null"/>.</returns>
    public static string? OptionalRate(decimal? value, int decimals) => value is { } rate ? Rate(rate, decimals) : null;

    /// <summary>Reads a stored JSON object.</summary>
    /// <param name="stored">The stored text.</param>
    /// <returns>The value, or <see langword="null"/> when nothing is stored.</returns>
    public static JsonElement? Json(string? stored)
    {
        if (string.IsNullOrWhiteSpace(stored))
        {
            return null;
        }

        using var document = JsonDocument.Parse(stored);
        return document.RootElement.Clone();
    }
}
