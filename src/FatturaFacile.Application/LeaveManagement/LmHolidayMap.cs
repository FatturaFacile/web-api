// <copyright file="LmHolidayMap.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.TimeTracking;
using FatturaFacile.Domain.LeaveManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>
/// The holidays of a period by day: the active calendars stored for the country (and canton or province), or, when there are none,
/// the statutory holidays (the Swiss federal and cantonal calendar, the Italian national holidays).
/// </summary>
/// <param name="calendars">The stored calendars.</param>
public sealed class LmHolidayMap(IRepository<LmHolidayCalendar> calendars)
{
    private const string DateFormat = "yyyy-MM-dd";

    private const int AscensionOffset = 39;

    /// <summary>Reads the holidays of a period.</summary>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <param name="country">The country, CH or IT.</param>
    /// <param name="canton">The canton or province, or null.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The holidays by day (yyyy-MM-dd).</returns>
    public Task<IReadOnlyDictionary<string, LmHolidayEntryDto>> ForPeriodAsync(DateOnly from, DateOnly to, string country, string? canton, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(country);
        return ForPeriodCoreAsync(from, to, country, canton, cancellationToken);
    }

    private static IEnumerable<LmHolidayEntryDto> Statutory(string country, int year, string? canton)
    {
        if (string.Equals(country, LmCountries.Switzerland, StringComparison.Ordinal))
        {
            return canton is null
                ? SwissHolidayCalendar.ForCanton(canton, year).Where(h => IsFederal(h.Date, year)).Select(h => Entry(DateOnly.FromDateTime(h.Date), h.Name, "federal"))
                : SwissHolidayCalendar.ForCanton(canton, year).Select(h => Entry(DateOnly.FromDateTime(h.Date), h.Name, "cantonal"));
        }

        var easterMonday = DateOnly.FromDateTime(SwissHolidayCalendar.EasterSunday(year)).AddDays(1);
        (DateOnly Date, string Name)[] days =
        [
            (new DateOnly(year, 1, 1), "Capodanno"),
            (new DateOnly(year, 1, 6), "Epifania"),
            (easterMonday, "Lunedì dell'Angelo"),
            (new DateOnly(year, 4, 25), "Festa della Liberazione"),
            (new DateOnly(year, 5, 1), "Festa del Lavoro"),
            (new DateOnly(year, 6, 2), "Festa della Repubblica"),
            (new DateOnly(year, 8, 15), "Assunzione di Maria"),
            (new DateOnly(year, 11, 1), "Ognissanti"),
            (new DateOnly(year, 12, 8), "Immacolata Concezione"),
            (new DateOnly(year, 12, 25), "Natale"),
            (new DateOnly(year, 12, 26), "Santo Stefano"),
        ];
        return days.Select(d => Entry(d.Date, d.Name, "national"));
    }

    /// <summary>Tells whether the day is kept by every canton: New Year, Ascension, the national day and Christmas.</summary>
    /// <param name="day">The day.</param>
    /// <param name="year">The year of the day.</param>
    /// <returns>True when every canton keeps the day.</returns>
    private static bool IsFederal(DateTime day, int year) =>
        day.Date == SwissHolidayCalendar.EasterSunday(year).AddDays(AscensionOffset).Date
        || (day.Month, day.Day) is (1, 1) or (8, 1) or (12, 25);

    private static LmHolidayEntryDto Entry(DateOnly date, string name, string scope) => new()
    {
        Date = date.ToString(DateFormat, CultureInfo.InvariantCulture),
        Name = name,
        Scope = scope,
        IsSunday = date.DayOfWeek == DayOfWeek.Sunday,
    };

    private async Task<IReadOnlyDictionary<string, LmHolidayEntryDto>> ForPeriodCoreAsync(DateOnly from, DateOnly to, string country, string? canton, CancellationToken cancellationToken)
    {
        var upper = country.ToUpperInvariant();
        var code = string.IsNullOrEmpty(canton) ? null : canton.ToUpperInvariant();
        int[] years = [.. new[] { from.Year, to.Year }.Distinct()];
        var stored = (await calendars.ListAsync(x => x.IsActive && x.Country == upper && years.Contains(x.Year), cancellationToken).ConfigureAwait(false))
            .Where(x => code is null || string.Equals(x.CantonOrProvinceCode, code, StringComparison.Ordinal));
        var map = new Dictionary<string, LmHolidayEntryDto>(StringComparer.Ordinal);
        foreach (var calendar in stored)
        {
            foreach (var entry in LmHolidayJson.Holidays(calendar.HolidaysJson))
            {
                map[entry.Date] = entry;
            }
        }

        if (map.Count == 0)
        {
            foreach (var year in years)
            {
                foreach (var entry in Statutory(upper, year, code))
                {
                    map[entry.Date] = entry;
                }
            }
        }

        return map;
    }
}
