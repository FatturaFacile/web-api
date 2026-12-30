// <copyright file="WorkflowCalendarRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation.Results;

namespace FatturaFacile.Application.Workflows.Calendars;

/// <summary>The field rules of a calendar.</summary>
public static class WorkflowCalendarRules
{
    /// <summary>The format of the working hours.</summary>
    public const string TimeFormat = "HH:mm";

    /// <summary>Checks the fields that were sent.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="calendar">The fields.</param>
    /// <param name="creating">Whether the calendar is new, so the name is required.</param>
    public static void Check(ICollection<ValidationFailure> failures, WorkflowCalendarFields calendar, bool creating)
    {
        ArgumentNullException.ThrowIfNull(calendar);
        if (creating || calendar.Name.HasValue)
        {
            ContractRules.Text(failures, "name", calendar.Name, Presence.Required, 150);
        }

        if (calendar.Timezone.Value is { } zone && !IsZone(zone))
        {
            ContractRules.Add(failures, "timezone", "The timezone field must be a valid time zone.");
        }

        Time(failures, "work_hours_start", calendar.WorkHoursStart);
        Time(failures, "work_hours_end", calendar.WorkHoursEnd);
    }

    /// <summary>Reads a working hour.</summary>
    /// <param name="text">The text.</param>
    /// <param name="time">The hour.</param>
    /// <returns>Whether the text is "HH:mm".</returns>
    public static bool TryTime(string? text, out TimeOnly time) =>
        TimeOnly.TryParseExact(text, TimeFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out time);

    private static bool IsZone(string zone) =>
        TimeZoneInfo.TryFindSystemTimeZoneById(zone, out var found) && (found.HasIanaId || string.Equals(zone, "UTC", StringComparison.Ordinal));

    private static void Time(ICollection<ValidationFailure> failures, string field, Optional<string?> value)
    {
        if (value.Value is { } text && !TryTime(text, out _))
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must match the format H:i.");
        }
    }
}
