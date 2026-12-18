// <copyright file="AttendanceHolidays.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.TimeTracking;
using FatturaFacile.Domain.Attendance;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Attendance;

/// <summary>
/// The public holidays of the labour regimes: the calendar of the canton (and the rows of the company) for Switzerland, the national
/// ones for Italy. A holiday counts only when it lasts the whole day.
/// </summary>
/// <param name="stored">The holidays stored by the company or shared.</param>
public sealed class AttendanceHolidays(IRepository<TimeHoliday> stored)
{
    private const string DefaultCanton = "TI";

    /// <summary>Loads the holidays of some years.</summary>
    /// <param name="jurisdiction">The labour regime.</param>
    /// <param name="canton">The canton of a Swiss employee.</param>
    /// <param name="years">The years.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The set of holidays.</returns>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S4457:Parameter validation in \"async\"/\"await\" methods should be done in non-async methods", Justification = "Awaited inline.")]
    public async Task<IReadOnlySet<DateOnly>> LoadAsync(string jurisdiction, string? canton, IEnumerable<int> years, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(years);
        var italy = string.Equals(jurisdiction, AttJurisdictions.Italy, StringComparison.Ordinal);
        var code = string.IsNullOrWhiteSpace(canton) ? DefaultCanton : canton.Trim().ToUpperInvariant();
        var storedCanton = italy ? null : code;
        var found = new HashSet<DateOnly>();
        foreach (var year in years.Distinct())
        {
            foreach (var day in italy ? Italian(year) : Swiss(code, year))
            {
                _ = found.Add(day);
            }

            var first = new DateOnly(year, 1, 1);
            var last = new DateOnly(year, 12, 31);
            var rows = await stored.ListAsync(
                x => x.HolidayDate >= first && x.HolidayDate <= last && (x.Canton == null || x.Canton == storedCanton),
                cancellationToken).ConfigureAwait(false);
            foreach (var row in rows.OrderBy(x => x.TenantId is not null).ThenBy(x => x.Canton is not null))
            {
                _ = row.DayFraction >= 1m ? found.Add(row.HolidayDate) : found.Remove(row.HolidayDate);
            }
        }

        return found;
    }

    private static IEnumerable<DateOnly> Swiss(string canton, int year) =>
        SwissHolidayCalendar.ForCanton(canton, year).Select(h => DateOnly.FromDateTime(h.Date));

    private static IEnumerable<DateOnly> Italian(int year)
    {
        var easterMonday = DateOnly.FromDateTime(SwissHolidayCalendar.EasterSunday(year).AddDays(1));
        return
        [
            new(year, 1, 1),
            new(year, 1, 6),
            easterMonday,
            new(year, 4, 25),
            new(year, 5, 1),
            new(year, 6, 2),
            new(year, 8, 15),
            new(year, 11, 1),
            new(year, 12, 8),
            new(year, 12, 25),
            new(year, 12, 26),
        ];
    }
}
