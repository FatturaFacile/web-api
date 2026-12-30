// <copyright file="SiemDates.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.Siem;

/// <summary>Parses the date filters.</summary>
public static class SiemDates
{
    /// <summary>Parses an ISO 8601 date or instant as UTC.</summary>
    /// <param name="value">The text.</param>
    /// <param name="endOfDay">Whether a bare date means the end of that day.</param>
    /// <returns>The instant, or <see langword="null"/> when the text is empty or invalid.</returns>
    public static DateTime? Parse(string? value, bool endOfDay)
    {
        if (!DateTimeOffset.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var parsed))
        {
            return null;
        }

        var moment = parsed.UtcDateTime;
        return endOfDay && value?.Length <= 10 ? moment.Date.AddDays(1).AddTicks(-1) : moment;
    }
}
