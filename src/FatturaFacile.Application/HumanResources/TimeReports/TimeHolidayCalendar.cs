// <copyright file="TimeHolidayCalendar.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Application.TimeTracking;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.HumanResources.TimeReports;

/// <summary>
/// The public holidays of a canton and year: the cantonal calendar, corrected by the rows of the company and the shared
/// ones (a row of the company beats a shared one, a row of the canton beats one for every canton).
/// </summary>
/// <param name="holidays">The stored holidays.</param>
public sealed class TimeHolidayCalendar(IRepository<TimeHoliday> holidays)
{
    private const string DefaultCanton = "TI";

    /// <summary>Lists the holidays of a year.</summary>
    /// <param name="canton">The canton, or null for the default one.</param>
    /// <param name="year">The year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The holidays ordered by date.</returns>
    public async Task<IReadOnlyList<TimeHolidayDto>> ForYearAsync(string? canton, int year, CancellationToken cancellationToken)
    {
        var code = string.IsNullOrWhiteSpace(canton) ? DefaultCanton : canton.Trim().ToUpperInvariant();
        var found = new SortedDictionary<string, TimeHolidayDto>(StringComparer.Ordinal);
        foreach (var (date, name) in SwissHolidayCalendar.ForCanton(code, year))
        {
            var day = Key(DateOnly.FromDateTime(date));
            found[day] = new TimeHolidayDto(day, name, 1m);
        }

        var first = new DateOnly(year, 1, 1);
        var last = new DateOnly(year, 12, 31);
        var stored = await holidays.ListAsync(x => x.HolidayDate >= first && x.HolidayDate <= last && (x.Canton == null || x.Canton == code), cancellationToken).ConfigureAwait(false);
        foreach (var row in stored.OrderBy(x => x.TenantId is not null).ThenBy(x => x.Canton is not null))
        {
            var day = Key(row.HolidayDate);
            found[day] = new TimeHolidayDto(day, row.Name, row.DayFraction);
        }

        return [.. found.Values];
    }

    private static string Key(DateOnly day) => day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
}
