// <copyright file="ForecastingDates.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.Forecasting;

/// <summary>The date format of the forecasting answers.</summary>
public static class ForecastingDates
{
    /// <summary>Writes a day.</summary>
    /// <param name="date">The day.</param>
    /// <returns>The day as yyyy-MM-dd.</returns>
    public static string Iso(DateOnly date) => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
}
