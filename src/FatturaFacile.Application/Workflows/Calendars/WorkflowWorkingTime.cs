// <copyright file="WorkflowWorkingTime.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Workflows;

namespace FatturaFacile.Application.Workflows.Calendars;

/// <summary>A business calendar with its days off, ready to count time limits on.</summary>
/// <param name="Calendar">The calendar, or null for calendar hours.</param>
/// <param name="Holidays">The days off.</param>
public sealed record WorkflowWorkingTime(WorkflowBusinessCalendar? Calendar, IReadOnlySet<DateOnly> Holidays)
{
    /// <summary>The moment a number of working hours after another one.</summary>
    /// <param name="fromUtc">The start, in UTC.</param>
    /// <param name="hours">The working hours.</param>
    /// <returns>The result, in UTC.</returns>
    public DateTime Add(DateTime fromUtc, int hours) => WorkflowBusinessHours.Add(fromUtc, hours, Calendar, Holidays);
}
