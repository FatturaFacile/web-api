// <copyright file="ShiftCalendar.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.HumanResources.TimeReports;

namespace FatturaFacile.Application.HumanResources.Shifts;

/// <summary>The public holidays of a canton in the days a plan covers.</summary>
/// <param name="calendar">The holiday calendar.</param>
public sealed class ShiftCalendar(TimeHolidayCalendar calendar)
{
    /// <summary>Reads the public holidays of the years a period touches.</summary>
    /// <param name="canton">The canton, or null for the default one.</param>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The names of the holidays by day.</returns>
    public async Task<IReadOnlyDictionary<DateOnly, string>> HolidaysAsync(string? canton, DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        var found = new Dictionary<DateOnly, string>();
        for (var year = from.Year; year <= to.Year; year++)
        {
            foreach (var holiday in await calendar.ForYearAsync(canton, year, cancellationToken).ConfigureAwait(false))
            {
                found[DateOnly.ParseExact(holiday.Date, "yyyy-MM-dd", CultureInfo.InvariantCulture)] = holiday.Name;
            }
        }

        return found;
    }
}
