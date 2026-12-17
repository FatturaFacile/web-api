// <copyright file="CmmsKpiCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.QualityMaintenance.Kpis;

/// <summary>Computes the maintenance indicators of a period.</summary>
/// <param name="orders">The work orders.</param>
/// <param name="profiles">The plant profiles.</param>
public sealed class CmmsKpiCalculator(IRepository<MaintenanceWorkOrder> orders, IRepository<QmcPlantAssetProfile> profiles)
{
    private static readonly string[] FailureTypes = ["corrective", "emergency"];

    private static readonly string[] PlannedTypes = [QmcPlantVocabulary.Preventive, QmcPlantVocabulary.Calibration];

    /// <summary>Computes the indicators.</summary>
    /// <param name="period">The period.</param>
    /// <param name="today">The current day of the tenant.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The indicators.</returns>
    public Task<CmmsKpiDto> CalculateAsync(QmcKpiPeriod period, DateOnly today, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(period);
        return CalculateCoreAsync(period, today, cancellationToken);
    }

    private static decimal? RepairHours(MaintenanceWorkOrder order)
    {
        decimal? elapsed = order.StartedAt is { } started && order.CompletedAt is { } completed
            ? Math.Abs((decimal)(completed - started).TotalMinutes) / 60m
            : null;
        return order.DowntimeHours > 0 ? order.DowntimeHours : elapsed;
    }

    private async Task<int> AssetCountAsync(QmcKpiPeriod period, CancellationToken cancellationToken)
    {
        var count = await profiles.CountAsync(x => x.OperationalStatus != "decommissioned", cancellationToken).ConfigureAwait(false);
        if (count > 0)
        {
            return count;
        }

        var from = period.From;
        var to = period.To;
        var scheduled = await orders.ListAsync(x => x.ScheduledDate >= from && x.ScheduledDate <= to, cancellationToken).ConfigureAwait(false);
        return scheduled.Select(x => x.AssetId).Distinct().Count();
    }

    private async Task<CmmsKpiDto> CalculateCoreAsync(QmcKpiPeriod period, DateOnly today, CancellationToken cancellationToken)
    {
        var start = period.Start;
        var end = period.End;
        var completed = await orders.ListAsync(x => x.Status == MaintenanceStatuses.Completed && x.CompletedAt >= start && x.CompletedAt < end, cancellationToken).ConfigureAwait(false);
        var failures = completed.Where(x => FailureTypes.Contains(x.MaintenanceType, StringComparer.Ordinal)).ToList();
        var downtime = completed.Sum(x => x.DowntimeHours);
        var repairs = failures.Select(RepairHours).OfType<decimal>().ToList();
        var assets = await AssetCountAsync(period, cancellationToken).ConfigureAwait(false);
        var fleetHours = assets * period.Hours;

        var from = period.From;
        var until = period.To < today ? period.To : today;
        var due = await orders.ListAsync(x => PlannedTypes.Contains(x.MaintenanceType) && x.Status != MaintenanceStatuses.Cancelled && x.ScheduledDate >= from && x.ScheduledDate <= until, cancellationToken).ConfigureAwait(false);
        var onTime = due.Count(x => string.Equals(x.Status, MaintenanceStatuses.Completed, StringComparison.Ordinal) && x.CompletedAt is { } done && DateOnly.FromDateTime(done) <= x.ScheduledDate);
        var open = MaintenanceStatuses.Open;

        return new CmmsKpiDto
        {
            Period = period.Dto,
            AssetCount = assets,
            Failures = failures.Count,
            MtbfHours = failures.Count > 0 && fleetHours > 0 ? QmcPercent.Round(Math.Max(0m, fleetHours - failures.Sum(x => x.DowntimeHours)) / failures.Count) : null,
            MttrHours = repairs.Count > 0 ? QmcPercent.Round(repairs.Average()) : null,
            AvailabilityPct = fleetHours > 0 ? QmcPercent.Round(Math.Clamp((fleetHours - downtime) * 100m / fleetHours, 0m, 100m)) : null,
            PmCompliancePct = QmcPercent.Of(onTime, due.Count),
            OpenBreakdownWo = await orders.CountAsync(x => x.MaintenanceType == "emergency" && open.Contains(x.Status), cancellationToken).ConfigureAwait(false),
            TotalDowntimeHours = QmcPercent.Round(downtime),
            TotalMaintenanceCost = QmcPercent.Round(completed.Sum(x => x.TotalCost)),
        };
    }
}
