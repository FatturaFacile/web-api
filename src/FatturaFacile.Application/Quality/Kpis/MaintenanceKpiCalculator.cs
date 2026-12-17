// <copyright file="MaintenanceKpiCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.AssetManagement;

namespace FatturaFacile.Application.Quality.Kpis;

/// <summary>The maintenance indicators of the dashboard.</summary>
public static class MaintenanceKpiCalculator
{
    /// <summary>Summarizes the work orders.</summary>
    /// <param name="orders">The work orders.</param>
    /// <param name="today">The reference date.</param>
    /// <returns>The summary.</returns>
    public static Area10EamDto Summarize(IReadOnlyCollection<MaintenanceWorkOrder> orders, DateOnly today)
    {
        ArgumentNullException.ThrowIfNull(orders);
        var live = orders.Where(o => !string.Equals(o.Status, MaintenanceStatuses.Cancelled, StringComparison.Ordinal)).ToList();
        var due = live.Where(o => string.Equals(o.MaintenanceType, "preventive", StringComparison.Ordinal) && o.ScheduledDate <= today).ToList();
        var onTime = due.Count(o => o.CompletedAt is { } done && DateOnly.FromDateTime(done) <= o.ScheduledDate);
        var corrective = live.Where(o => string.Equals(o.MaintenanceType, "corrective", StringComparison.Ordinal) || string.Equals(o.MaintenanceType, "emergency", StringComparison.Ordinal)).ToList();
        var repaired = corrective
            .Where(o => string.Equals(o.Status, MaintenanceStatuses.Completed, StringComparison.Ordinal) && o.CompletedAt is not null)
            .OrderBy(o => o.CompletedAt)
            .ToList();
        double[] hours =
        [
            .. repaired.Where(o => o.StartedAt is not null).Select(o => Math.Max(0, (o.CompletedAt!.Value - o.StartedAt!.Value).TotalHours)),
        ];
        decimal? mtbf = repaired.Count > 1
            ? Math.Round((decimal)(repaired[^1].CompletedAt!.Value - repaired[0].CompletedAt!.Value).TotalDays / (repaired.Count - 1), 1, MidpointRounding.AwayFromZero)
            : null;

        return new Area10EamDto
        {
            PmCompliancePercent = due.Count == 0 ? null : Math.Round(onTime * 100m / due.Count, 1, MidpointRounding.AwayFromZero),
            MttrHours = hours.Length == 0 ? null : Math.Round((decimal)hours.Average(), 2, MidpointRounding.AwayFromZero),
            MtbfDays = mtbf,
            OpenBreakdownWorkOrders = corrective.Count(o => MaintenanceStatuses.Open.Contains(o.Status, StringComparer.Ordinal)),
            TotalMaintenanceCost = live.Where(o => string.Equals(o.Status, MaintenanceStatuses.Completed, StringComparison.Ordinal)).Sum(o => o.TotalCost).ToString("F2", CultureInfo.InvariantCulture),
        };
    }
}
