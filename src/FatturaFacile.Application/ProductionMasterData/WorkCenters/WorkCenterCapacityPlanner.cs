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
/// <param name="orders">The production orders.</param>
/// <param name="operations">The production order operations.</param>
public sealed class WorkCenterCapacityPlanner(
    IRepository<ManufacturingWorkCenterShift> shifts,
    IRepository<ManufacturingCalendarDay> exceptions,
    IRepository<ManufacturingProductionOrder> orders,
    IRepository<ProductionOrderOperation> operations)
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

    private static CapacityDayDto Day(ManufacturingWorkCenter center, DateOnly date, (decimal Gross, decimal Load) hours, bool isException)
    {
        var (gross, load) = hours;
        var available = gross * center.EfficiencyRate / 100m * center.AvailabilityRate / 100m;

        return new CapacityDayDto(
            date,
            Math.Round(gross, 2, MidpointRounding.AwayFromZero),
            Math.Round(available, 2, MidpointRounding.AwayFromZero),
            Math.Round(load, 2, MidpointRounding.AwayFromZero),
            available > 0m ? Math.Round(load / available * 100m, 2, MidpointRounding.AwayFromZero) : null,
            isException);
    }

    private async Task<IReadOnlyList<CapacityDayDto>> ListAsyncCoreAsync(ManufacturingWorkCenter center, DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        var id = center.Id;
        var week = (await shifts.ListAsync(s => s.WorkCenterId == id, cancellationToken).ConfigureAwait(false)).ToDictionary(s => s.Weekday, s => s.AvailableHours);
        var dated = (await exceptions.ListAsync(e => e.WorkCenterId == id && e.CalendarDate >= from && e.CalendarDate <= to, cancellationToken).ConfigureAwait(false))
            .ToDictionary(e => e.CalendarDate, e => e.AvailableHours);
        var booked = await BookedHoursAsync(id, from, to, cancellationToken).ConfigureAwait(false);
        var rows = new List<CapacityDayDto>();
        for (var date = from; date <= to; date = date.AddDays(1))
        {
            var isException = dated.TryGetValue(date, out var gross);
            if (!isException)
            {
                var weekday = date.DayOfWeek == DayOfWeek.Sunday ? 7 : (int)date.DayOfWeek;
                gross = week.Count == 0 ? center.CapacityHoursPerDay : week.GetValueOrDefault(weekday);
            }

            rows.Add(Day(center, date, (gross, booked.GetValueOrDefault(date)), isException));
        }

        return rows;
    }

    private async Task<Dictionary<DateOnly, decimal>> BookedHoursAsync(Guid centerId, DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        var open = await operations.ListAsync(
            o => o.WorkCenterId == centerId && o.Status != ProductionOrderOperation.Done && o.ScheduledDate >= from && o.ScheduledDate <= to,
            cancellationToken).ConfigureAwait(false);
        var orderIds = open.Select(o => o.ProductionOrderId).Distinct().ToList();
        var running = (await orders.ListAsync(
            o => orderIds.Contains(o.Id) && (o.Status == ManufacturingProductionOrder.Released || o.Status == ManufacturingProductionOrder.InProgress),
            cancellationToken).ConfigureAwait(false)).Select(o => o.Id).ToHashSet();
        return open
            .Where(o => running.Contains(o.ProductionOrderId))
            .GroupBy(o => o.ScheduledDate!.Value)
            .ToDictionary(g => g.Key, g => g.Sum(o => o.RemainingMinutes) / 60m);
    }
}
