// <copyright file="ListTimeHolidaysQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.TimeTracking;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.WorkingTime;

/// <summary>
/// Handles <see cref="ListTimeHolidaysQuery"/>: the holidays of the canton, corrected by the rows of the company and
/// the shared ones (a row of the company beats a shared one, a row of the canton beats one for every canton).
/// </summary>
/// <param name="actors">The actors.</param>
/// <param name="profiles">The recording profiles.</param>
/// <param name="holidays">The stored holidays.</param>
/// <param name="clock">The clock.</param>
public sealed class ListTimeHolidaysQueryHandler(TimeActors actors, IRepository<TimeProfile> profiles, IRepository<TimeHoliday> holidays, TimeProvider clock)
    : IRequestHandler<ListTimeHolidaysQuery, IReadOnlyList<TimeHolidayDto>>
{
    private const string DefaultCanton = "TI";

    /// <inheritdoc/>
    public Task<IReadOnlyList<TimeHolidayDto>> Handle(ListTimeHolidaysQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string Key(DateOnly day) => day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private async Task<IReadOnlyList<TimeHolidayDto>> HandleCoreAsync(ListTimeHolidaysQuery request, CancellationToken cancellationToken)
    {
        var canton = request.Canton;
        if (canton is null)
        {
            var userId = actors.RequireUserId();
            canton = (await profiles.ListAsync(x => x.UserId == userId, cancellationToken).ConfigureAwait(false)).FirstOrDefault()?.Canton;
        }

        var code = string.IsNullOrWhiteSpace(canton) ? DefaultCanton : canton.Trim().ToUpperInvariant();
        var year = request.Year ?? TimeClock.ToLocal(clock.GetUtcNow().UtcDateTime).Year;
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
}
