// <copyright file="GetMaintenanceSummaryQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AssetManagement.Maintenance;

/// <summary>Handles <see cref="GetMaintenanceSummaryQuery"/>: counts, costs of the completed orders, MTBF and MTTR.</summary>
/// <param name="assets">The assets.</param>
/// <param name="orders">The work orders.</param>
public sealed class GetMaintenanceSummaryQueryHandler(IRepository<ManagedAsset> assets, IRepository<MaintenanceWorkOrder> orders)
    : IRequestHandler<GetMaintenanceSummaryQuery, MaintenanceSummaryDto>
{
    /// <inheritdoc/>
    public Task<MaintenanceSummaryDto> Handle(GetMaintenanceSummaryQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static decimal? MeanDaysBetween(IReadOnlyList<DateTime> failures) =>
        failures.Count > 1
            ? Math.Round((decimal)(failures[^1] - failures[0]).TotalDays / (failures.Count - 1), 1, MidpointRounding.AwayFromZero)
            : null;

    private static decimal? MeanHoursToRepair(IReadOnlyList<MaintenanceWorkOrder> repairs)
    {
        var hours = repairs.Where(o => o.StartedAt != null).Select(o => Math.Abs((o.CompletedAt!.Value - o.StartedAt!.Value).TotalHours)).ToList();
        return hours.Count == 0 ? null : AssetFormat.Round2((decimal)hours.Average());
    }

    private async Task<MaintenanceSummaryDto> HandleCoreAsync(GetMaintenanceSummaryQuery request, CancellationToken cancellationToken)
    {
        if (!await assets.AnyAsync(a => a.Id == request.AssetId, cancellationToken).ConfigureAwait(false))
        {
            throw AssetManagementErrors.AssetNotFound();
        }

        var all = await orders.ListAsync(o => o.AssetId == request.AssetId, cancellationToken).ConfigureAwait(false);
        var completed = all.Where(o => string.Equals(o.Status, MaintenanceStatuses.Completed, StringComparison.Ordinal)).ToList();
        var repairs = completed
            .Where(o => MaintenanceLookups.FailureTypes.Contains(o.MaintenanceType, StringComparer.Ordinal))
            .OrderBy(o => o.CompletedAt)
            .ToList();
        return new MaintenanceSummaryDto
        {
            AssetId = request.AssetId,
            WorkOrdersTotal = all.Count,
            WorkOrdersOpen = all.Count(o => MaintenanceStatuses.Open.Contains(o.Status, StringComparer.Ordinal)),
            WorkOrdersCompleted = completed.Count,
            LaborCost = AssetFormat.Money(completed.Sum(o => o.LaborCost)),
            PartsCost = AssetFormat.Money(completed.Sum(o => o.PartsCost)),
            ExternalServiceCost = AssetFormat.Money(completed.Sum(o => o.ExternalServiceCost)),
            TotalCost = AssetFormat.Money(completed.Sum(o => o.TotalCost)),
            CapitalizedCost = AssetFormat.Money(completed.Where(o => o.CapitalizeAsUpgrade).Sum(o => o.TotalCost)),
            DowntimeHours = AssetFormat.Money(completed.Sum(o => o.DowntimeHours)),
            LastCompletedAt = completed.Max(o => o.CompletedAt),
            MeanDaysBetweenFailures = MeanDaysBetween([.. repairs.Select(o => o.CompletedAt!.Value)]),
            MeanTimeToRepairHours = MeanHoursToRepair(repairs),
        };
    }
}
