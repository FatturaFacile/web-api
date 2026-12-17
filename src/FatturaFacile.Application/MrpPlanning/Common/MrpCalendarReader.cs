// <copyright file="MrpCalendarReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.MrpPlanning.Engine;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.MrpPlanning.Common;

/// <summary>Reads the daily minutes and the alternatives of work centers.</summary>
/// <param name="centers">The work centers.</param>
/// <param name="shifts">The weekly shifts.</param>
/// <param name="exceptions">The dated exceptions.</param>
public sealed class MrpCalendarReader(
    IRepository<ManufacturingWorkCenter> centers,
    IRepository<ManufacturingWorkCenterShift> shifts,
    IRepository<ManufacturingCalendarDay> exceptions)
{
    /// <summary>Reads the calendars of work centers and of their alternatives.</summary>
    /// <param name="ids">The work centers.</param>
    /// <param name="from">The first day of the exceptions.</param>
    /// <param name="to">The last day of the exceptions.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The calendars and the alternatives.</returns>
    public Task<(IReadOnlyDictionary<Guid, WorkCenterCalendar> Calendars, IReadOnlyDictionary<Guid, IReadOnlyList<Guid>> Alternatives)> ReadAsync(IEnumerable<Guid> ids, DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(ids);
        return ReadCoreAsync([.. ids.Distinct()], from, to, cancellationToken);
    }

    private static int Minutes(ManufacturingWorkCenter center, decimal hours) =>
        (int)Math.Round(hours * center.EfficiencyRate / 100m * center.AvailabilityRate / 100m * 60m, MidpointRounding.AwayFromZero);

    private async Task<(IReadOnlyDictionary<Guid, WorkCenterCalendar> Calendars, IReadOnlyDictionary<Guid, IReadOnlyList<Guid>> Alternatives)> ReadCoreAsync(List<Guid> ids, DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        var main = await centers.ListAsync(c => ids.Contains(c.Id), cancellationToken).ConfigureAwait(false);
        var others = main.SelectMany(c => c.AlternateWorkCenterIds).Except(ids).Distinct().ToList();
        var rows = main.Concat(await centers.ListAsync(c => others.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToList();
        var all = rows.ConvertAll(c => c.Id);
        var weeks = (await shifts.ListAsync(s => all.Contains(s.WorkCenterId), cancellationToken).ConfigureAwait(false)).ToLookup(s => s.WorkCenterId);
        var dated = (await exceptions.ListAsync(e => all.Contains(e.WorkCenterId) && e.CalendarDate >= from && e.CalendarDate <= to, cancellationToken).ConfigureAwait(false))
            .ToLookup(e => e.WorkCenterId);
        var calendars = rows.ToDictionary(
            c => c.Id,
            c =>
            {
                var week = weeks[c.Id].ToDictionary(s => s.Weekday, s => s.AvailableHours);
                decimal Gross(int day) => (week.Count, day) switch
                {
                    (int and > 0, _) => week.GetValueOrDefault(day),
                    (_, <= 5) => c.CapacityHoursPerDay,
                    _ => 0m,
                };

                var weekly = Enumerable.Range(1, 7)
                    .Select(day => Minutes(c, Gross(day)))
                    .ToList();
                return new WorkCenterCalendar(c.Id, weekly, dated[c.Id].ToDictionary(e => e.CalendarDate, e => Minutes(c, e.AvailableHours)));
            });
        var alternatives = main.Where(c => c.AlternateWorkCenterIds.Count > 0).ToDictionary(c => c.Id, c => (IReadOnlyList<Guid>)[.. c.AlternateWorkCenterIds]);
        return (calendars, alternatives);
    }
}
