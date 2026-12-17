// <copyright file="MpsRecalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.MasterSchedule.Engine;
using FatturaFacile.Domain.MasterSchedule;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.MasterSchedule.Common;

/// <summary>Recalculates netting, receipts, balances, available to promise and rough-cut capacity of a horizon.</summary>
/// <param name="store">The schedule reader.</param>
/// <param name="sync">The bucket builder.</param>
/// <param name="capacity">The capacity reader.</param>
/// <param name="loads">The capacity loads.</param>
/// <param name="horizons">The horizons.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class MpsRecalculator(
    MpsStore store,
    MpsBucketSync sync,
    MpsCapacityReader capacity,
    IRepository<MpsRccpLoad> loads,
    IRepository<MpsPlanningHorizon> horizons,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
{
    /// <summary>Recalculates and saves; frozen buckets keep their confirmed receipt.</summary>
    /// <param name="horizon">The tracked horizon.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The figures.</returns>
    public Task<MpsRecalculationDto> RecalculateAsync(MpsPlanningHorizon horizon, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(horizon);
        return RecalculateAsyncCoreAsync(horizon, cancellationToken);
    }

    private static IReadOnlyList<MpsProjected> Project(MpsPlanningHorizon horizon, MpsItemSchedule schedule, IReadOnlyList<MpsTimeBucket> buckets)
    {
        // Inside the frozen zone only the orders count; a typed forecast is kept.
        var forecast = buckets.Select(b => string.Equals(b.TimeFenceZone, MpsVocabulary.Frozen, StringComparison.Ordinal) && !b.ForecastIsManual ? 0m : b.ForecastDemandQty).ToList();
        var firm = buckets.Select(b => b.FirmSalesOrderQty).ToList();
        var netted = MpsNetting.Net(
            forecast, firm, schedule.NetDemandConsumptionRule ?? horizon.NetDemandConsumptionRule, horizon.ConsumptionBackwardBuckets, horizon.ConsumptionForwardBuckets);
        var inputs = buckets.Select((b, i) => new MpsBucketInput(netted[i].Net, firm[i], b.IsFrozen, b.ConfirmedMpsReceiptQty, b.ConfirmedIsManual)).ToList();
        var fixedQty = string.Equals(schedule.LotSizingPolicy, MpsVocabulary.EconomicOrderQty, StringComparison.Ordinal) ? schedule.EoqQty : schedule.FixedOrderQty;
        var projected = MpsProjection.Project(inputs, new MpsParameters(
            schedule.LotSizingPolicy, schedule.InitialOnHandQty, schedule.SafetyStockQty, fixedQty, schedule.PeriodOrderBuckets, schedule.MinimumOrderQty, schedule.OrderMultipleQty));
        for (var index = 0; index < buckets.Count; index++)
        {
            var bucket = buckets[index];
            bucket.ConsumedForecastQty = netted[index].Consumed;
            bucket.NetDemandQty = netted[index].Net;
            bucket.SuggestedMpsReceiptQty = projected[index].Suggested;
            bucket.ConfirmedMpsReceiptQty = projected[index].Confirmed;
            bucket.ProjectedAvailableBalancePab = projected[index].Balance;
            bucket.AvailableToPromiseAtp = projected[index].Atp;
        }

        return projected;
    }

    private async Task<int> RebuildLoadsAsync(
        MpsPlanningHorizon horizon, IReadOnlyList<MpsItemSchedule> schedules, List<(int Bucket, Guid Item, decimal Quantity)> receipts, CancellationToken cancellationToken)
    {
        var horizonId = horizon.Id;
        foreach (var old in await loads.ListAsync(l => l.HorizonId == horizonId, cancellationToken).ConfigureAwait(false))
        {
            loads.Remove(old);
        }

        var routings = await capacity.RoutingsAsync(schedules.Select(s => s.MfgItemId), horizon.AnchorDate, cancellationToken).ConfigureAwait(false);
        var ids = routings.Values.SelectMany(r => r).Select(r => r.WorkCenterId).Distinct().ToList();
        var periods = MpsBucketPlanner.Plan(horizon.HorizonStart, horizon.HorizonEnd, horizon.BucketGranularity);
        var (names, hours) = await capacity.AvailableAsync(ids, periods, horizon.WorkingCalendarId, cancellationToken).ConfigureAwait(false);
        var overloaded = 0;
        foreach (var load in MpsRccp.Calculate(receipts, routings, hours))
        {
            overloaded += load.Overloaded ? 1 : 0;
            await loads.AddAsync(
                new MpsRccpLoad
                {
                    HorizonId = horizon.Id,
                    WorkCenterId = load.WorkCenterId,
                    WorkCenterName = names[load.WorkCenterId],
                    PeriodStart = periods[load.BucketIndex].Start,
                    PeriodEnd = periods[load.BucketIndex].End,
                    AvailableHours = load.AvailableHours,
                    RequiredHours = load.RequiredHours,
                    LoadPct = load.LoadPct,
                    IsOverloaded = load.Overloaded,
                },
                cancellationToken).ConfigureAwait(false);
        }

        return overloaded;
    }

    private async Task<MpsRecalculationDto> RecalculateAsyncCoreAsync(MpsPlanningHorizon horizon, CancellationToken cancellationToken)
    {
        var schedules = await store.SchedulesAsync(horizon.Id, cancellationToken).ConfigureAwait(false);
        var (rows, added) = await sync.SyncAsync(horizon, schedules, cancellationToken).ConfigureAwait(false);
        var receipts = new List<(int Bucket, Guid Item, decimal Quantity)>();
        var negative = 0;
        var belowSafety = 0;
        foreach (var schedule in schedules)
        {
            var buckets = rows[schedule.Id];
            var projected = Project(horizon, schedule, buckets);
            for (var index = 0; index < buckets.Count; index++)
            {
                receipts.Add((buckets[index].BucketIndex, schedule.MfgItemId, projected[index].Receipt));
                negative += projected[index].Balance < 0m ? 1 : 0;
                belowSafety += projected[index].Balance < schedule.SafetyStockQty ? 1 : 0;
            }

            await sync.StageAsync(buckets, added, cancellationToken).ConfigureAwait(false);
        }

        var overloaded = await RebuildLoadsAsync(horizon, schedules, receipts, cancellationToken).ConfigureAwait(false);
        horizon.LastRecalculatedAt = clock.UtcNow;
        horizons.Update(horizon);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new(schedules.Count, rows.Values.Sum(r => r.Count), negative, belowSafety, overloaded);
    }
}
