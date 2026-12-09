// <copyright file="DefaultInterest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Reminders;

/// <summary>
/// The statutory default interest, pro rata on the days past the due date; francs are rounded to five centimes.
/// </summary>
public static class DefaultInterest
{
    private const decimal DaysPerYear = 365m;
    private const decimal Percent = 100m;
    private const decimal FiveCentimeSteps = 20m;

    /// <summary>
    /// Computes the interest.
    /// </summary>
    /// <param name="outstanding">The outstanding amount.</param>
    /// <param name="ratePercent">The yearly rate.</param>
    /// <param name="dueDate">The due date.</param>
    /// <param name="today">The current day.</param>
    /// <param name="currency">The invoice currency.</param>
    /// <returns>The interest, zero before the due date.</returns>
    public static decimal Compute(decimal outstanding, decimal ratePercent, DateOnly? dueDate, DateOnly today, string currency)
    {
        if (dueDate is not { } due || due >= today || outstanding <= 0m || ratePercent <= 0m)
        {
            return 0m;
        }

        var raw = (today.DayNumber - due.DayNumber) * outstanding * ratePercent / (DaysPerYear * Percent);
        return string.Equals(currency, "CHF", StringComparison.OrdinalIgnoreCase)
            ? Math.Round(raw * FiveCentimeSteps, 0, MidpointRounding.AwayFromZero) / FiveCentimeSteps
            : Math.Round(raw, 2, MidpointRounding.AwayFromZero);
    }
}
