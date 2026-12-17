// <copyright file="WorkCenterCapacityPlanner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ProductionMasterData.WorkCenters;

/// <summary>
/// The capacity of a work center per day. The gross hours are the dated exception, else the weekly calendar of the
/// weekday, else the daily capacity of the work center when it has no weekly calendar.
/// </summary>
/// <param name="shifts">The weekly calendar.</param>
/// <param name="exceptions">The dated exceptions.</param>
public sealed class WorkCenterCapacityPlanner(
    IRepository<ManufacturingWorkCenterShift> shifts,
    IRepository<ManufacturingCalendarDay> exceptions)
{
    /// <summary>Lists the days of the window.</summary>
    /// <param name="center">The work center.</param>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The days.</returns>
    public Task<IReadOnlyList<CapacityDayDto>> ListAsync(ManufacturingWorkCenter center, DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(center);
        return ListAsyncCoreAsync(center, from, to, cancellationToken);
    }

    private static CapacityDayDto Day(ManufacturingWorkCenter center, DateOnly date, decimal gross, bool isException)
    {
        var available = gross * center.EfficiencyRate / 100m * center.AvailabilityRate / 100m;

        // ponytail: the load comes from the operations of production orders (slice T1-121); none exist yet.
        const decimal load = 0m;
        return new CapacityDayDto(
            date,
            Math.Round(gross, 2, MidpointRounding.AwayFromZero),
            Math.Round(available, 2, MidpointRounding.AwayFromZero),
            load,
            available > 0m ? Math.Round(load / available * 100m, 2, MidpointRounding.AwayFromZero) : null,
            isException);
    }

    private async Task<IReadOnlyList<CapacityDayDto>> ListAsyncCoreAsync(ManufacturingWorkCenter center, DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        var id = center.Id;
        var week = (await shifts.ListAsync(s => s.WorkCenterId == id, cancellationToken).ConfigureAwait(false)).ToDictionary(s => s.Weekday, s => s.AvailableHours);
        var dated = (await exceptions.ListAsync(e => e.WorkCenterId == id && e.CalendarDate >= from && e.CalendarDate <= to, cancellationToken).ConfigureAwait(false))
            .ToDictionary(e => e.CalendarDate, e => e.AvailableHours);
        var rows = new List<CapacityDayDto>();
        for (var date = from; date <= to; date = date.AddDays(1))
        {
            var isException = dated.TryGetValue(date, out var gross);
            if (!isException)
            {
                var weekday = date.DayOfWeek == DayOfWeek.Sunday ? 7 : (int)date.DayOfWeek;
                gross = week.Count == 0 ? center.CapacityHoursPerDay : week.GetValueOrDefault(weekday);
            }

            rows.Add(Day(center, date, gross, isException));
        }

        return rows;
    }
}
