// <copyright file="DueMaintenancePlanFinder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.QualityMaintenance.Schedules;

/// <summary>Finds the active plans of assets that are due by date, meter reading or plant counters.</summary>
/// <param name="plans">The plans.</param>
/// <param name="readings">The meter readings.</param>
/// <param name="profiles">The plant profiles.</param>
public sealed class DueMaintenancePlanFinder(IRepository<MaintenancePlan> plans, IRepository<AssetMeterReading> readings, IRepository<QmcPlantAssetProfile> profiles)
{
    /// <summary>Finds the due plans.</summary>
    /// <param name="today">The current day of the tenant.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The due plans.</returns>
    public async Task<IReadOnlyList<DueMaintenancePlan>> FindAsync(DateOnly today, CancellationToken cancellationToken)
    {
        var active = await plans.ListAsync(x => x.IsActive && x.AssetId != null, cancellationToken).ConfigureAwait(false);
        var assetIds = active.Where(x => x.NextDueMeter != null).Select(x => x.AssetId!.Value).Distinct().ToList();
        var meters = await readings.ListAsync(x => assetIds.Contains(x.AssetId), cancellationToken).ConfigureAwait(false);
        var counters = (await profiles.ListAsync(x => assetIds.Contains(x.AssetId), cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.AssetId);
        var due = new List<DueMaintenancePlan>();
        foreach (var plan in active.OrderBy(x => x.NextDueDate))
        {
            var byTime = !string.Equals(plan.TriggerType, "meter", StringComparison.Ordinal)
                && plan.NextDueDate is { } date
                && date.AddDays(-plan.LeadTimeDays) <= today;
            if (byTime || ByMeter(plan, meters, counters.GetValueOrDefault(plan.AssetId!.Value)))
            {
                due.Add(new DueMaintenancePlan(plan, byTime));
            }
        }

        return due;
    }

    private static bool ByMeter(MaintenancePlan plan, IReadOnlyList<AssetMeterReading> meters, QmcPlantAssetProfile? profile)
    {
        if (string.Equals(plan.TriggerType, "time", StringComparison.Ordinal) || plan.NextDueMeter is not { } next || plan.MeterCode is not { } code)
        {
            return false;
        }

        var measured = meters.Any(x => x.AssetId == plan.AssetId && string.Equals(x.MeterCode, code, StringComparison.Ordinal) && x.ReadingValue >= next);
        return measured || Counter(profile, code) >= next;
    }

    private static decimal? Counter(QmcPlantAssetProfile? profile, string code)
    {
        var cycles = string.Equals(code, QmcPlantVocabulary.CyclesMeterCode, StringComparison.Ordinal) ? profile?.CycleCount : null;
        return string.Equals(code, profile?.HoursMeterCode, StringComparison.Ordinal) ? profile?.OperatingHours : cycles;
    }
}
