// <copyright file="SddCollectionDates.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Treasury.SddCollections;

/// <summary>The rules of a collection date.</summary>
public static class SddCollectionDates
{
    /// <summary>Requires a TARGET business day at least one business day after today.</summary>
    /// <param name="date">The collection date.</param>
    /// <param name="today">Today.</param>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The date is not allowed.</exception>
    public static void Require(DateOnly date, DateOnly today)
    {
        if (!TargetCalendar.IsBusinessDay(date))
        {
            throw SddCollectionErrors.NotBusinessDay();
        }

        if (date < TargetCalendar.AddBusinessDays(today, 1))
        {
            throw SddCollectionErrors.DateTooSoon();
        }
    }
}
