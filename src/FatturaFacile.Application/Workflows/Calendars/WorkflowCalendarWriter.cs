// <copyright file="WorkflowCalendarWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Workflows;

namespace FatturaFacile.Application.Workflows.Calendars;

/// <summary>Writes the fields of a calendar; one calendar at most is the default.</summary>
/// <param name="calendars">The calendars.</param>
public sealed class WorkflowCalendarWriter(IRepository<WorkflowBusinessCalendar> calendars)
{
    /// <summary>Applies the fields that were sent.</summary>
    /// <param name="calendar">The calendar.</param>
    /// <param name="fields">The fields, already validated.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The task.</returns>
    public Task ApplyAsync(WorkflowBusinessCalendar calendar, WorkflowCalendarFields fields, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(calendar);
        ArgumentNullException.ThrowIfNull(fields);
        return ApplyCoreAsync(calendar, fields, cancellationToken);
    }

    private async Task ApplyCoreAsync(WorkflowBusinessCalendar calendar, WorkflowCalendarFields fields, CancellationToken cancellationToken)
    {
        calendar.Name = fields.Name.Value?.Trim() ?? calendar.Name;
        calendar.Timezone = fields.Timezone.Value ?? calendar.Timezone;
        calendar.WorkMonday = fields.WorkMonday.Value ?? calendar.WorkMonday;
        calendar.WorkTuesday = fields.WorkTuesday.Value ?? calendar.WorkTuesday;
        calendar.WorkWednesday = fields.WorkWednesday.Value ?? calendar.WorkWednesday;
        calendar.WorkThursday = fields.WorkThursday.Value ?? calendar.WorkThursday;
        calendar.WorkFriday = fields.WorkFriday.Value ?? calendar.WorkFriday;
        calendar.WorkSaturday = fields.WorkSaturday.Value ?? calendar.WorkSaturday;
        calendar.WorkSunday = fields.WorkSunday.Value ?? calendar.WorkSunday;
        if (WorkflowCalendarRules.TryTime(fields.WorkHoursStart.Value, out var start))
        {
            calendar.WorkHoursStart = start;
        }

        if (WorkflowCalendarRules.TryTime(fields.WorkHoursEnd.Value, out var end))
        {
            calendar.WorkHoursEnd = end;
        }

        if (calendar.WorkHoursEnd <= calendar.WorkHoursStart)
        {
            throw RequestValidationException.ForField("work_hours_end", "The work hours end field must be a time after work hours start.");
        }

        if (!Enum.GetValues<DayOfWeek>().Any(calendar.Works))
        {
            throw RequestValidationException.ForField("work_monday", "At least one working day is required.");
        }

        calendar.IsDefault = fields.IsDefault.Value ?? calendar.IsDefault;
        if (fields.IsDefault.Value is true)
        {
            var id = calendar.Id;
            foreach (var other in await calendars.ListAsync(c => c.IsDefault && c.Id != id, cancellationToken).ConfigureAwait(false))
            {
                other.IsDefault = false;
                calendars.Update(other);
            }
        }
    }
}
