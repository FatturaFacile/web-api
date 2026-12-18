// <copyright file="RpHolidayCalendar.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProductionMasterData.WorkingCalendars;
using FatturaFacile.Application.TimeTracking;
using FatturaFacile.Domain.ResourceCapacity;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>The holidays of a working location: the national and regional calendar, the patron saint and the recorded local holidays.</summary>
public static class RpHolidayCalendar
{
    /// <summary>Resolves the holidays of a year, ordered by date.</summary>
    /// <param name="location">The working location.</param>
    /// <param name="year">The year.</param>
    /// <param name="local">The recorded local holidays of the country; rows of a tenant win over generic rows of the same day.</param>
    /// <returns>The holidays.</returns>
    public static IReadOnlyList<RpHolidayDto> Resolve(RpWorkLocation location, int year, IEnumerable<RpLocalHoliday> local)
    {
        ArgumentNullException.ThrowIfNull(location);
        ArgumentNullException.ThrowIfNull(local);
        var country = location.Country.ToUpperInvariant();
        var days = new SortedDictionary<DateOnly, RpHolidayDto>();

        if (string.Equals(country, "CH", StringComparison.Ordinal))
        {
            foreach (var (date, name) in SwissHolidayCalendar.ForCanton(location.Region, year))
            {
                var day = DateOnly.FromDateTime(date);
                days[day] = new RpHolidayDto(day, name, 1m);
            }
        }
        else if (string.Equals(country, "IT", StringComparison.Ordinal))
        {
            foreach (var (day, name) in ItalianHolidayCalendar.ForProvince(location.Region, year))
            {
                days[day] = new RpHolidayDto(day, name, 1m);
            }

            if (RpPatronSaints.Find(location.Municipality, year) is { } saint)
            {
                days[saint.Date] = saint;
            }
        }

        foreach (var row in local.OrderBy(r => r.TenantId is not null).ThenBy(r => r.Id))
        {
            if (Applies(row, country, location, year))
            {
                var day = new DateOnly(year, row.Month, row.Day);
                days[day] = new RpHolidayDto(day, row.Name, row.DayFraction);
            }
        }

        return [.. days.Values];
    }

    private static bool Applies(RpLocalHoliday row, string country, RpWorkLocation location, int year) =>
        string.Equals(row.Country, country, StringComparison.OrdinalIgnoreCase)
        && Covers(row, location)
        && OccursIn(row, year);

    private static bool Covers(RpLocalHoliday row, RpWorkLocation location) =>
        (row.RegionCode is null || string.Equals(row.RegionCode, location.Region, StringComparison.OrdinalIgnoreCase))
        && (row.Municipality is null || string.Equals(row.Municipality, location.Municipality, StringComparison.OrdinalIgnoreCase));

    private static bool OccursIn(RpLocalHoliday row, int year) => (row.Year is null || row.Year == year) && IsDate(year, row.Month, row.Day);

    private static bool IsDate(int year, int month, int day) => month is >= 1 and <= 12 && day >= 1 && day <= DateTime.DaysInMonth(year, month);
}
