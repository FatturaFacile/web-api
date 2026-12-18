// <copyright file="LmDates.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>Reads and writes the days of the leave management requests (yyyy-MM-dd).</summary>
public static class LmDates
{
    private const string Format = "yyyy-MM-dd";

    /// <summary>Reads a day.</summary>
    /// <param name="text">The text.</param>
    /// <param name="date">The day.</param>
    /// <returns>True when the text is a day in the format yyyy-MM-dd.</returns>
    public static bool TryParse(string? text, out DateOnly date) =>
        DateOnly.TryParseExact(text, Format, CultureInfo.InvariantCulture, DateTimeStyles.None, out date);

    /// <summary>Writes a day.</summary>
    /// <param name="date">The day.</param>
    /// <returns>The text.</returns>
    public static string Text(DateOnly date) => date.ToString(Format, CultureInfo.InvariantCulture);
}
