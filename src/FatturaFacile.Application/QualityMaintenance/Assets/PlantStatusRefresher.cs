// <copyright file="PlantStatusRefresher.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.QualityMaintenance.Assets;

/// <summary>
/// Keeps the operational status of a plant coherent with its open work orders and condition readings. Call it after saving.
/// </summary>
/// <param name="book">The plant assets.</param>
/// <param name="orders">The work orders.</param>
/// <param name="details">The work order details.</param>
/// <param name="rules">The condition rules.</param>
/// <param name="readings">The condition readings.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class PlantStatusRefresher(
    PlantAssetBook book,
    IRepository<MaintenanceWorkOrder> orders,
    IRepository<QmcWorkOrderDetail> details,
    IRepository<QmcConditionRule> rules,
    IRepository<QmcConditionReading> readings,
    IUnitOfWork unitOfWork)
{
    private const string Decommissioned = "decommissioned";

    /// <summary>Refreshes the status of an asset and saves it; a decommissioned asset is never changed.</summary>
    /// <param name="assetId">The asset.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>A task.</returns>
    public async Task RefreshAsync(Guid assetId, CancellationToken cancellationToken)
    {
        var (profile, isNew) = await book.ProfileAsync(assetId, cancellationToken).ConfigureAwait(false);
        if (string.Equals(profile.OperationalStatus, Decommissioned, StringComparison.Ordinal))
        {
            return;
        }

        var status = await ResolveAsync(assetId, cancellationToken).ConfigureAwait(false);
        if (!isNew && string.Equals(profile.OperationalStatus, status, StringComparison.Ordinal))
        {
            return;
        }

        profile.OperationalStatus = status;
        await book.StoreAsync(profile, isNew, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task<string> ResolveAsync(Guid assetId, CancellationToken cancellationToken)
    {
        var statuses = MaintenanceStatuses.Open;
        var open = await orders.ListAsync(x => x.AssetId == assetId && statuses.Contains(x.Status), cancellationToken).ConfigureAwait(false);
        var ids = open.Select(x => x.Id).ToList();
        var rows = await details.ListAsync(x => ids.Contains(x.WorkOrderId), cancellationToken).ConfigureAwait(false);
        if (rows.Any(x => string.Equals(x.Kind, "breakdown", StringComparison.Ordinal)))
        {
            return "breakdown";
        }

        var stopping = rows.Where(x => x.StopsAsset).Select(x => x.WorkOrderId).ToHashSet();
        var halted = open.Any(x => string.Equals(x.Status, MaintenanceStatuses.InProgress, StringComparison.Ordinal) && (x.DowntimeStartedAt is not null || stopping.Contains(x.Id)));
        return halted ? "under_maintenance" : await ConditionStatusAsync(assetId, cancellationToken).ConfigureAwait(false);
    }

    private async Task<string> ConditionStatusAsync(Guid assetId, CancellationToken cancellationToken)
    {
        var active = await rules.ListAsync(x => x.AssetId == assetId && x.IsActive, cancellationToken).ConfigureAwait(false);
        var ids = active.Select(x => x.Id).ToList();
        var recorded = await readings.ListAsync(x => ids.Contains(x.RuleId), cancellationToken).ConfigureAwait(false);
        var degraded = recorded
            .GroupBy(x => x.RuleId)
            .Select(x => x.OrderByDescending(r => r.ReadAt).ThenByDescending(r => r.CreatedAt).First())
            .Any(x => !string.Equals(x.Status, "normal", StringComparison.Ordinal));
        return degraded ? "degraded" : QmcPlantVocabulary.DefaultOperationalStatus;
    }
}
