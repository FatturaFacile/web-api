// <copyright file="ImportMpsDemandCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.MasterSchedule.Common;
using FatturaFacile.Application.MasterSchedule.Engine;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.MasterSchedule;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.MasterSchedule.Plan;

/// <summary>Handles <see cref="ImportMpsDemandCommand"/>.</summary>
/// <param name="store">The schedule reader.</param>
/// <param name="horizons">The horizons.</param>
/// <param name="schedules">The schedules.</param>
/// <param name="items">The items.</param>
/// <param name="sync">The bucket builder.</param>
/// <param name="sources">The demand and stock reader.</param>
/// <param name="recalculator">The recalculation.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class ImportMpsDemandCommandHandler(
    MpsStore store,
    IRepository<MpsPlanningHorizon> horizons,
    IRepository<MpsItemSchedule> schedules,
    IRepository<ManufacturingItem> items,
    MpsBucketSync sync,
    MpsItemSources sources,
    MpsRecalculator recalculator,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ImportMpsDemandCommand, MpsImportResultDto>
{
    /// <inheritdoc/>
    public Task<MpsImportResultDto> Handle(ImportMpsDemandCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MpsImportResultDto> HandleCoreAsync(ImportMpsDemandCommand request, CancellationToken cancellationToken)
    {
        var horizon = await store.HorizonAsync(request.HorizonId, cancellationToken).ConfigureAwait(false);
        var planned = await store.SchedulesAsync(horizon.Id, cancellationToken).ConfigureAwait(false);
        var (rows, added) = await sync.SyncAsync(horizon, planned, cancellationToken).ConfigureAwait(false);
        var periods = MpsBucketPlanner.Plan(horizon.HorizonStart, horizon.HorizonEnd, horizon.BucketGranularity);
        var source = request.Source ?? MpsVocabulary.SourceAuto;
        var itemIds = planned.Select(s => s.MfgItemId).ToList();
        var byId = (await items.ListAsync(i => itemIds.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id);
        var forecastCount = 0;
        var orderCount = 0;
        var skipped = 0;
        var fallback = 0;
        IReadOnlyDictionary<int, decimal> none = new Dictionary<int, decimal>();
        foreach (var schedule in planned)
        {
            var buckets = rows[schedule.Id];
            if (byId.TryGetValue(schedule.MfgItemId, out var item))
            {
                var forecast = string.Equals(source, MpsVocabulary.SourceQuota, StringComparison.Ordinal)
                    ? none
                    : await sources.ForecastAsync(item, periods, cancellationToken).ConfigureAwait(false);
                var quota = string.Equals(source, MpsVocabulary.SourceForecast, StringComparison.Ordinal)
                    ? none
                    : await sources.QuotaAsync(item, schedule.SalesQuotaSharePct, periods, cancellationToken).ConfigureAwait(false);
                var firm = await sources.FirmOrdersAsync(item, periods, cancellationToken).ConfigureAwait(false);
                foreach (var bucket in buckets)
                {
                    var index = bucket.BucketIndex;
                    bucket.FirmSalesOrderQty = firm.GetValueOrDefault(index);
                    orderCount += firm.ContainsKey(index) ? 1 : 0;
                    if (bucket.ForecastIsManual)
                    {
                        continue;
                    }

                    if (string.Equals(bucket.TimeFenceZone, MpsVocabulary.Frozen, StringComparison.Ordinal))
                    {
                        skipped++;
                        continue;
                    }

                    var hasForecast = forecast.TryGetValue(index, out var quantity);
                    if (!hasForecast && quota.TryGetValue(index, out quantity))
                    {
                        fallback++;
                        forecastCount++;
                    }

                    forecastCount += hasForecast ? 1 : 0;
                    bucket.ForecastDemandQty = quantity;
                }

                if (request.SyncOnHand)
                {
                    schedule.InitialOnHandQty = await sources.OnHandAsync(item, schedule.WarehouseId, cancellationToken).ConfigureAwait(false);
                    schedules.Update(schedule);
                }
            }

            await sync.StageAsync(buckets, added, cancellationToken).ConfigureAwait(false);
        }

        horizon.LastImportAt = clock.UtcNow;
        horizons.Update(horizon);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var recalculation = request.Recalculate ? await recalculator.RecalculateAsync(horizon, cancellationToken).ConfigureAwait(false) : null;
        return new(new(planned.Count, forecastCount, orderCount, skipped, fallback), recalculation);
    }
}
