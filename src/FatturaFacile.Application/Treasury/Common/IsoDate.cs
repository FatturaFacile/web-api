// <copyright file="IsoDate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.Treasury.Common;

/// <summary>Reads the days sent in a query string, such as "2026-01-31".</summary>
public static class IsoDate
{
    /// <summary>Reads a day.</summary>
    /// <param name="text">The text.</param>
    /// <param name="date">The day.</param>
    /// <returns><see langword="true"/> when the text is a day.</returns>
    public static bool TryParse(string? text, out DateOnly date) =>
        DateOnly.TryParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out date);
}
