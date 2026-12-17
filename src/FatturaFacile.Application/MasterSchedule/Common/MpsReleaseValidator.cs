// <copyright file="MpsReleaseValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.MasterSchedule.Queries;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.MasterSchedule;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.MasterSchedule.Common;

/// <summary>The checks before a release.</summary>
/// <param name="store">The schedule reader.</param>
/// <param name="items">The items.</param>
/// <param name="loads">The capacity loads.</param>
public sealed class MpsReleaseValidator(MpsStore store, IRepository<ManufacturingItem> items, IRepository<MpsRccpLoad> loads)
{
    /// <summary>Checks a horizon.</summary>
    /// <param name="horizon">The horizon.</param>
    /// <param name="scheduleIds">The schedules to check, all when empty.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The findings.</returns>
    public Task<MpsReleaseValidationDto> ValidateAsync(MpsPlanningHorizon horizon, IReadOnlyCollection<Guid> scheduleIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(horizon);
        ArgumentNullException.ThrowIfNull(scheduleIds);
        return ValidateAsyncCoreAsync(horizon, scheduleIds, cancellationToken);
    }

    private async Task<MpsReleaseValidationDto> ValidateAsyncCoreAsync(MpsPlanningHorizon horizon, IReadOnlyCollection<Guid> scheduleIds, CancellationToken cancellationToken)
    {
        var schedules = (await store.SchedulesAsync(horizon.Id, cancellationToken).ConfigureAwait(false))
            .Where(s => scheduleIds.Count == 0 || scheduleIds.Contains(s.Id)).ToList();
        var buckets = await store.BucketsAsync(horizon.Id, cancellationToken).ConfigureAwait(false);
        var itemIds = schedules.ConvertAll(s => s.MfgItemId);
        var codes = (await items.ListAsync(i => itemIds.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id, i => i.ItemCode);
        var negative = new List<MpsBalanceFindingDto>();
        var belowSafety = new List<MpsBalanceFindingDto>();
        var receiptDates = new HashSet<DateOnly>();
        var count = 0;
        var quantity = 0m;
        foreach (var schedule in schedules)
        {
            var code = codes.GetValueOrDefault(schedule.MfgItemId) ?? schedule.MfgItemId.ToString();
            foreach (var bucket in buckets[schedule.Id])
            {
                var balance = bucket.ProjectedAvailableBalancePab;
                if (balance < 0m)
                {
                    negative.Add(new(schedule.Id, code, bucket.PeriodStart, balance, SafetyStock: null));
                }
                else if (balance < schedule.SafetyStockQty)
                {
                    belowSafety.Add(new(schedule.Id, code, bucket.PeriodStart, balance, schedule.SafetyStockQty));
                }

                if (bucket.ConfirmedMpsReceiptQty is > 0m)
                {
                    count++;
                    quantity += bucket.ConfirmedMpsReceiptQty.Value;
                    _ = receiptDates.Add(bucket.PeriodStart);
                }
            }
        }

        var blocking = new List<string>();
        if (horizon.LastRecalculatedAt is null)
        {
            blocking.Add("plan_not_calculated");
        }

        if (count == 0)
        {
            blocking.Add("nothing_to_release");
        }

        var horizonId = horizon.Id;
        var overloads = (await loads.ListAsync(l => l.HorizonId == horizonId && l.IsOverloaded, cancellationToken).ConfigureAwait(false))
            .Where(l => receiptDates.Contains(l.PeriodStart))
            .OrderBy(l => l.PeriodStart)
            .Select(l => new MpsOverloadFindingDto(l.WorkCenterId, l.WorkCenterName, l.PeriodStart, l.LoadPct))
            .ToList();
        return new(
            blocking.Count == 0,
            negative.Count > 0 || overloads.Count > 0,
            blocking,
            new MpsReceiptsDto(count, quantity, schedules.Count),
            negative,
            belowSafety,
            overloads);
    }
}
