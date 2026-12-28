// <copyright file="OaiRemoteValues.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json.Nodes;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Reads numbers and instants of an answer of the service.</summary>
public static class OaiRemoteValues
{
    private const DateTimeStyles Utc = DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal;

    /// <summary>Gets the first non empty text of the members.</summary>
    /// <param name="source">The object.</param>
    /// <param name="names">The members, in order.</param>
    /// <returns>The text, or <see langword="null"/>.</returns>
    public static string? Text(JsonObject? source, params string[] names)
    {
        ArgumentNullException.ThrowIfNull(names);
        return names.Select(n => OaiText.Read(source, n)).FirstOrDefault(v => !string.IsNullOrEmpty(v));
    }

    /// <summary>Gets the first member that is an amount.</summary>
    /// <param name="source">The object.</param>
    /// <param name="names">The members, in order.</param>
    /// <returns>The amount rounded to cents, or <see langword="null"/>.</returns>
    public static decimal? Amount(JsonObject? source, params string[] names)
    {
        ArgumentNullException.ThrowIfNull(names);
        foreach (var name in names)
        {
            if (decimal.TryParse(OaiText.Read(source, name), NumberStyles.Float, CultureInfo.InvariantCulture, out var value)
                && Math.Abs(value) < 10_000_000_000_000m)
            {
                return Math.Round(value, 2, MidpointRounding.AwayFromZero);
            }
        }

        return null;
    }

    /// <summary>Reads an instant.</summary>
    /// <param name="value">The text.</param>
    /// <returns>The instant in UTC, or <see langword="null"/>.</returns>
    public static DateTime? Instant(string? value) =>
        DateTime.TryParse(value, CultureInfo.InvariantCulture, Utc, out var instant) ? instant : null;

    /// <summary>Reads a day, ignoring a time of day.</summary>
    /// <param name="value">The text.</param>
    /// <returns>The day, or <see langword="null"/>.</returns>
    public static DateOnly? Day(string? value) =>
        DateTimeOffset.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var instant)
            ? DateOnly.FromDateTime(instant.DateTime)
            : null;
}
