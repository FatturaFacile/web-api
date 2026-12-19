// <copyright file="RosterPeriodRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ShiftPlanning;

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>The rules of the shape and of the life cycle of a roster period.</summary>
public static class RosterPeriodRules
{
    /// <summary>Gets the last day of a period: six days after the start of a week, the end of the month for a month.</summary>
    /// <param name="periodType">The type of the period.</param>
    /// <param name="start">The first day.</param>
    /// <returns>The last day.</returns>
    public static DateOnly EndOf(string periodType, DateOnly start) =>
        string.Equals(periodType, RosterPeriodTypes.Weekly, StringComparison.Ordinal)
            ? start.AddDays(6)
            : new DateOnly(start.Year, start.Month, DateTime.DaysInMonth(start.Year, start.Month));

    /// <summary>Checks that a period spans the days its type promises: seven for a week, one calendar month for a month.</summary>
    /// <param name="period">The period.</param>
    /// <exception cref="Domain.Exceptions.BusinessRuleViolationException">The period is not well formed.</exception>
    public static void AssertWellFormed(RosterSchedulePeriod period)
    {
        ArgumentNullException.ThrowIfNull(period);
        var weekly = string.Equals(period.PeriodType, RosterPeriodTypes.Weekly, StringComparison.Ordinal);
        var valid = weekly
            ? period.EndDate.DayNumber - period.StartDate.DayNumber == 6
            : period.StartDate.Day == 1 && period.EndDate == EndOf(period.PeriodType, period.StartDate);
        if (!valid)
        {
            throw RosterErrors.PeriodMalformed();
        }
    }
}
