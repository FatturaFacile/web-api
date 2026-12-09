// <copyright file="ParkDay.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;

namespace FatturaFacile.Application.AdventureParks.Common;

/// <summary>
/// The day a park screen looks at: the "date" query parameter as "yyyy-MM-dd", today when it is empty.
/// </summary>
public static class ParkDay
{
    /// <summary>The format of the parameter.</summary>
    public const string Format = "yyyy-MM-dd";

    /// <summary>Tells whether the parameter is empty or a valid day.</summary>
    /// <param name="value">The parameter.</param>
    /// <returns><see langword="true"/> when it can be resolved.</returns>
    public static bool IsValid(string? value) =>
        string.IsNullOrEmpty(value) || DateOnly.TryParseExact(value, Format, CultureInfo.InvariantCulture, DateTimeStyles.None, out _);

    /// <summary>Gets the day of the parameter, if there is one.</summary>
    /// <param name="value">The parameter, already validated.</param>
    /// <returns>The day, or <see langword="null"/> when the parameter is empty.</returns>
    public static DateOnly? ParseOrNull(string? value) =>
        string.IsNullOrEmpty(value) ? null : DateOnly.ParseExact(value, Format, CultureInfo.InvariantCulture);

    /// <summary>Gets the day of the parameter.</summary>
    /// <param name="value">The parameter, already validated.</param>
    /// <param name="clock">The clock.</param>
    /// <returns>The day, today when the parameter is empty.</returns>
    public static DateOnly Resolve(string? value, IDateTimeProvider clock)
    {
        ArgumentNullException.ThrowIfNull(clock);
        return ParseOrNull(value) ?? DateOnly.FromDateTime(clock.UtcNow);
    }
}
