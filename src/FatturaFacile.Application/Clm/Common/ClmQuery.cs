// <copyright file="ClmQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.Clm.Common;

/// <summary>
/// Reads the filter values of the CLM list endpoints the way Laravel does ("filter_var" and integer casts).
/// </summary>
public static class ClmQuery
{
    private static readonly string[] TrueValues = ["1", "true", "on", "yes"];

    /// <summary>Reads a boolean filter: "1", "true", "on" and "yes" are true, any other text is false.</summary>
    /// <param name="value">The raw value, or null.</param>
    /// <returns>The flag, or null when the filter was not sent.</returns>
    public static bool? Flag(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : TrueValues.Contains(value.Trim(), StringComparer.OrdinalIgnoreCase);

    /// <summary>Reads a whole number filter.</summary>
    /// <param name="value">The raw value, or null.</param>
    /// <returns>The number, or null when the filter was not sent or is not a number.</returns>
    public static int? Number(string? value) =>
        int.TryParse(value, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var number) ? number : null;

    /// <summary>Reads an identifier filter.</summary>
    /// <param name="value">The raw value, or null.</param>
    /// <returns>The identifier, or null when the filter was not sent or is not a UUID.</returns>
    public static Guid? Id(string? value) => Guid.TryParse(value, out var id) ? id : null;

    /// <summary>Reads a date filter.</summary>
    /// <param name="value">The raw value, or null.</param>
    /// <returns>The day, or null when the filter was not sent or is not a date.</returns>
    public static DateOnly? Day(string? value) =>
        DateOnly.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.None, out var day) ? day : null;
}
