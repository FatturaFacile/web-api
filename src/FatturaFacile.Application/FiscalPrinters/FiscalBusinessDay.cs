// <copyright file="FiscalBusinessDay.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>The business date of an instant in the country of a device.</summary>
public static class FiscalBusinessDay
{
    /// <summary>Converts a UTC instant.</summary>
    /// <param name="utc">The instant.</param>
    /// <param name="countryCode">"IT" or "CH".</param>
    /// <returns>The local date.</returns>
    public static DateOnly Of(DateTime utc, string countryCode)
    {
        var zone = TimeZoneInfo.FindSystemTimeZoneById(string.Equals(countryCode, "CH", StringComparison.Ordinal) ? "Europe/Zurich" : "Europe/Rome");
        return DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc, DateTimeKind.Utc), zone));
    }
}
