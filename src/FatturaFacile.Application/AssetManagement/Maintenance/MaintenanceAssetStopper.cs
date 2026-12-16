// <copyright file="MaintenanceAssetStopper.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.AssetManagement.Maintenance;

/// <summary>
/// Puts an asset under maintenance, remembering the status to go back to, and restores it when no other open work order keeps it
/// stopped.
/// </summary>
/// <param name="assets">The assets.</param>
/// <param name="orders">The work orders.</param>
public sealed class MaintenanceAssetStopper(IRepository<ManagedAsset> assets, IRepository<MaintenanceWorkOrder> orders)
{
    private const string StatusKey = "status_before_maintenance";

    /// <summary>Puts the asset under maintenance; a second order does not overwrite the remembered status.</summary>
    /// <param name="asset">The asset.</param>
    public void Stop(ManagedAsset asset)
    {
        ArgumentNullException.ThrowIfNull(asset);
        if (string.Equals(asset.Status, AssetStatuses.UnderMaintenance, StringComparison.Ordinal))
        {
            return;
        }

        asset.MetadataJson = AssetMetadata.Set(asset.MetadataJson, StatusKey, asset.Status);
        asset.Status = AssetStatuses.UnderMaintenance;
        assets.Update(asset);
    }

    /// <summary>Restores the status of the asset when the order being closed is the last one that stops it.</summary>
    /// <param name="asset">The asset.</param>
    /// <param name="closingOrderId">The work order being completed or cancelled.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task RestoreAsync(ManagedAsset asset, Guid closingOrderId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(asset);
        return RestoreCoreAsync(asset, closingOrderId, cancellationToken);
    }

    private static bool Stops(MaintenanceWorkOrder order)
    {
        if (string.Equals(order.Status, MaintenanceStatuses.InProgress, StringComparison.Ordinal) && order.DowntimeStartedAt is not null)
        {
            return true;
        }

        var failure = MaintenanceLookups.FailureTypes.Contains(order.MaintenanceType, StringComparer.Ordinal) || string.Equals(order.Priority, "critical", StringComparison.Ordinal);
        return failure && MaintenanceStatuses.Open.Contains(order.Status, StringComparer.Ordinal);
    }

    private async Task RestoreCoreAsync(ManagedAsset asset, Guid closingOrderId, CancellationToken cancellationToken)
    {
        if (!string.Equals(asset.Status, AssetStatuses.UnderMaintenance, StringComparison.Ordinal))
        {
            return;
        }

        var assetId = asset.Id;
        var others = await orders.ListAsync(o => o.AssetId == assetId && o.Id != closingOrderId, cancellationToken).ConfigureAwait(false);
        if (others.Any(Stops))
        {
            return;
        }

        var previous = AssetMetadata.ReadString(asset.MetadataJson, StatusKey);
        asset.Status = previous is null || string.Equals(previous, AssetStatuses.UnderMaintenance, StringComparison.Ordinal) ? AssetStatuses.InService : previous;
        asset.MetadataJson = AssetMetadata.Remove(asset.MetadataJson, StatusKey);
        assets.Update(asset);
    }
}
