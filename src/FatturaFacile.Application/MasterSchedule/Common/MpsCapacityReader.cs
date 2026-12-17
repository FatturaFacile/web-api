// <copyright file="MpsCapacityReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.MasterSchedule.Engine;
using FatturaFacile.Application.MrpPlanning.Common;
using FatturaFacile.Application.ProductionMasterData.Routings;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.MasterSchedule.Common;

/// <summary>Reads the routing hours of the items and the available hours of their work centres.</summary>
/// <param name="catalog">The routing catalog.</param>
/// <param name="routingReader">The routing reader.</param>
/// <param name="centers">The work centres.</param>
/// <param name="calendars">The work centre capacity reader shared with MRP.</param>
/// <param name="workingDays">The calendar.</param>
public sealed class MpsCapacityReader(
    RoutingCatalog catalog,
    RoutingReader routingReader,
    IRepository<ManufacturingWorkCenter> centers,
    MrpCalendarReader calendars,
    MpsWorkingDays workingDays)
{
    /// <summary>Reads the in-house hours per unit of the effective routing of each item.</summary>
    /// <param name="itemIds">The items.</param>
    /// <param name="date">The date the routing is effective on.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The loads per item.</returns>
    public Task<IReadOnlyDictionary<Guid, IReadOnlyList<MpsRoutingLoad>>> RoutingsAsync(IEnumerable<Guid> itemIds, DateOnly date, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(itemIds);
        return RoutingsAsyncCoreAsync(itemIds, date, cancellationToken);
    }

    /// <summary>Reads the names and available hours of work centres.</summary>
    /// <param name="ids">The work centres.</param>
    /// <param name="periods">The periods.</param>
    /// <param name="calendarId">The calendar used by centres without their own.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The names and the hours per period.</returns>
    public Task<(IReadOnlyDictionary<Guid, string> Names, IReadOnlyDictionary<Guid, IReadOnlyList<decimal>> Hours)> AvailableAsync(
        IReadOnlyCollection<Guid> ids, IReadOnlyList<MpsPeriod> periods, Guid? calendarId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(ids);
        ArgumentNullException.ThrowIfNull(periods);
        return AvailableAsyncCoreAsync(ids, periods, calendarId, cancellationToken);
    }

    private async Task<IReadOnlyDictionary<Guid, IReadOnlyList<MpsRoutingLoad>>> RoutingsAsyncCoreAsync(IEnumerable<Guid> itemIds, DateOnly date, CancellationToken cancellationToken)
    {
        var result = new Dictionary<Guid, IReadOnlyList<MpsRoutingLoad>>();
        foreach (var itemId in itemIds.Distinct())
        {
            if (await catalog.FindEffectiveAsync(itemId, date, cancellationToken).ConfigureAwait(false) is not { } routing)
            {
                continue;
            }

            var operations = await routingReader.ListOperationsAsync(routing.Id, cancellationToken).ConfigureAwait(false);
            var perCenter = operations.Where(o => !o.IsSubcontracted).GroupBy(o => o.WorkCenterId)
                .Select(g => new MpsRoutingLoad(g.Key, g.Sum(o => o.SetupTimeMinutes) / 60m, g.Sum(o => o.RunTimeMinutesPerUnit) / 60m));
            result[itemId] = [.. perCenter];
        }

        return result;
    }

    private async Task<(IReadOnlyDictionary<Guid, string> Names, IReadOnlyDictionary<Guid, IReadOnlyList<decimal>> Hours)> AvailableAsyncCoreAsync(
        IReadOnlyCollection<Guid> ids, IReadOnlyList<MpsPeriod> periods, Guid? calendarId, CancellationToken cancellationToken)
    {
        var names = new Dictionary<Guid, string>();
        var hours = new Dictionary<Guid, IReadOnlyList<decimal>>();
        if (ids.Count == 0 || periods.Count == 0)
        {
            return (names, hours);
        }

        var wanted = ids.ToList();
        var rows = await centers.ListAsync(c => wanted.Contains(c.Id), cancellationToken).ConfigureAwait(false);
        var (byCenter, _) = await calendars.ReadAsync(wanted, periods[0].Start, periods[^1].End, cancellationToken).ConfigureAwait(false);
        foreach (var center in rows)
        {
            var works = await workingDays.PredicateAsync(center.WorkingCalendarId ?? calendarId, cancellationToken).ConfigureAwait(false);
            var units = Math.Max(1, center.ParallelCapacityUnits);
            var capacity = byCenter[center.Id];
            names[center.Id] = center.Name;
            var perPeriod = periods.Select(p =>
            {
                var minutes = Enumerable.Range(0, p.End.DayNumber - p.Start.DayNumber + 1)
                    .Select(i => p.Start.AddDays(i)).Where(works).Sum(capacity.AvailableMinutes);
                return Math.Round(minutes * units / 60m, 4, MidpointRounding.AwayFromZero);
            });
            hours[center.Id] = [.. perPeriod];
        }

        return (names, hours);
    }
}
