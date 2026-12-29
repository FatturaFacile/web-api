// <copyright file="DeadlineCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.CertifiedMail;

/// <summary>
/// End of a term from the date of the legal notification: that day does not count, a term in months ends on the same day
/// number (or the last day of a shorter month) and a non working day moves the end forward.
/// </summary>
public static class DeadlineCalculator
{
    /// <summary>Computes a term.</summary>
    /// <param name="notifiedOn">The day of the notification.</param>
    /// <param name="value">The length.</param>
    /// <param name="unit">Days or months.</param>
    /// <param name="jurisdiction">IT or CH.</param>
    /// <returns>The computation.</returns>
    public static DeadlineComputation Compute(DateOnly notifiedOn, int value, string unit, string jurisdiction)
    {
        var raw = string.Equals(unit, CertifiedMailVocabulary.Months, StringComparison.Ordinal) ? notifiedOn.AddMonths(value) : notifiedOn.AddDays(value);
        var due = HolidayCalendar.RollForward(jurisdiction, raw);
        return new DeadlineComputation(notifiedOn, raw, due, due != raw);
    }

    /// <summary>A term without a length ends the day of the notification.</summary>
    /// <param name="notifiedOn">The day of the notification.</param>
    /// <returns>The computation.</returns>
    public static DeadlineComputation Immediate(DateOnly notifiedOn) => new(notifiedOn, notifiedOn, notifiedOn, CalendarAdjusted: false);
}
