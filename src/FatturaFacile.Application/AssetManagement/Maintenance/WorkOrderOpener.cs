// <copyright file="WorkOrderOpener.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.AssetManagement.Maintenance;

/// <summary>
/// Opens a work order. A corrective, emergency or critical one puts the asset under maintenance. The large maintenance approval
/// workflow of the legacy module is not ported.
/// </summary>
/// <param name="assets">The assets.</param>
/// <param name="orders">The work orders.</param>
/// <param name="stopper">The status keeper of the assets.</param>
/// <param name="clock">The clock.</param>
public sealed class WorkOrderOpener(IRepository<ManagedAsset> assets, IRepository<MaintenanceWorkOrder> orders, MaintenanceAssetStopper stopper, IDateTimeProvider clock)
{
    /// <summary>Adds the work order; the caller saves.</summary>
    /// <param name="draft">The values.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The work order.</returns>
    public Task<MaintenanceWorkOrder> OpenAsync(WorkOrderDraft draft, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(draft);
        return OpenCoreAsync(draft, cancellationToken);
    }

    private async Task<MaintenanceWorkOrder> OpenCoreAsync(WorkOrderDraft draft, CancellationToken cancellationToken)
    {
        var asset = await assets.GetByIdAsync(draft.AssetId, cancellationToken).ConfigureAwait(false) ?? throw AssetManagementErrors.AssetNotFound();
        if (AssetStatuses.ClosedStatuses.Contains(asset.Status, StringComparer.Ordinal))
        {
            throw AssetManagementErrors.MaintenanceAssetClosed(asset.AssetNumber);
        }

        var order = new MaintenanceWorkOrder
        {
            AssetId = asset.Id,
            PlanId = draft.PlanId,
            WorkOrderNumber = AssetNumbering.Dated("MWO", clock.UtcNow),
            MaintenanceType = draft.MaintenanceType,
            Priority = draft.Priority,
            ScheduledDate = draft.ScheduledDate ?? DateOnly.FromDateTime(clock.UtcNow),
            EstimatedCost = AssetFormat.Round2(draft.EstimatedCost),
            AssignedTechnicianId = draft.TechnicianId,
            ProblemDescription = draft.ProblemDescription,
        };
        await orders.AddAsync(order, cancellationToken).ConfigureAwait(false);
        if (MaintenanceLookups.FailureTypes.Contains(draft.MaintenanceType, StringComparer.Ordinal) || string.Equals(draft.Priority, "critical", StringComparison.Ordinal))
        {
            stopper.Stop(asset);
        }

        return order;
    }
}
