// <copyright file="CmmsWorkOrderAssetSync.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AssetManagement.Maintenance;
using FatturaFacile.Application.Cmms.Assets;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Cmms;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Cmms.WorkOrders;

/// <summary>Keeps the asset register and the operational status of an asset in step with its work orders.</summary>
/// <param name="assetBook">The asset reader.</param>
/// <param name="assets">The managed assets.</param>
/// <param name="orders">The work orders.</param>
/// <param name="profiles">The plant profiles.</param>
/// <param name="stopper">The status keeper of the asset register.</param>
public sealed class CmmsWorkOrderAssetSync(
    CmmsAssetBook assetBook,
    IRepository<ManagedAsset> assets,
    IRepository<MaintenanceWorkOrder> orders,
    IRepository<QmcPlantAssetProfile> profiles,
    MaintenanceAssetStopper stopper)
{
    /// <summary>Puts the asset of a failure under maintenance in the register; the caller saves.</summary>
    /// <param name="order">The work order.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>A task.</returns>
    public Task StopAsync(MaintenanceWorkOrder order, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        return StopCoreAsync(order, cancellationToken);
    }

    /// <summary>
    /// Marks the asset as under maintenance while an order is in progress, and gives it back once the order ends; the caller saves.
    /// </summary>
    /// <param name="order">The work order.</param>
    /// <param name="status">The status the order moves to.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>A task.</returns>
    public Task ApplyAsync(MaintenanceWorkOrder order, string status, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(status);
        return ApplyCoreAsync(order, status, cancellationToken);
    }

    private async Task StopCoreAsync(MaintenanceWorkOrder order, CancellationToken cancellationToken)
    {
        if (string.Equals(CmmsWorkOrderVocabulary.Type(order.MaintenanceType), CmmsWorkOrderVocabulary.Corrective, StringComparison.Ordinal)
            && await assets.GetByIdAsync(order.AssetId, cancellationToken).ConfigureAwait(false) is { } asset)
        {
            stopper.Stop(asset);
        }
    }

    private async Task ApplyCoreAsync(MaintenanceWorkOrder order, string status, CancellationToken cancellationToken)
    {
        if (string.Equals(status, CmmsWorkOrderVocabulary.InProgress, StringComparison.Ordinal))
        {
            await StopCoreAsync(order, cancellationToken).ConfigureAwait(false);
            await SetOperationalAsync(order.AssetId, CmmsVocabulary.InMaintenance, cancellationToken).ConfigureAwait(false);
            return;
        }

        if (!string.Equals(status, CmmsWorkOrderVocabulary.Completed, StringComparison.Ordinal) && !string.Equals(status, CmmsWorkOrderVocabulary.Cancelled, StringComparison.Ordinal))
        {
            return;
        }

        if (await assets.GetByIdAsync(order.AssetId, cancellationToken).ConfigureAwait(false) is { } asset)
        {
            await stopper.RestoreAsync(asset, order.Id, cancellationToken).ConfigureAwait(false);
        }

        var assetId = order.AssetId;
        var orderId = order.Id;
        if (!await orders.AnyAsync(x => x.AssetId == assetId && x.Id != orderId && x.Status == MaintenanceStatuses.InProgress, cancellationToken).ConfigureAwait(false))
        {
            await SetOperationalAsync(assetId, CmmsVocabulary.Active, cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task SetOperationalAsync(Guid assetId, string status, CancellationToken cancellationToken)
    {
        var (profile, isNew) = await assetBook.ProfileAsync(assetId, cancellationToken).ConfigureAwait(false);
        var current = CmmsVocabulary.ToStatus(profile.OperationalStatus);

        // Only an asset under repair is given back: a standby or decommissioned one keeps its status.
        var unchanged = string.Equals(status, CmmsVocabulary.Active, StringComparison.Ordinal)
            ? !string.Equals(current, CmmsVocabulary.InMaintenance, StringComparison.Ordinal)
            : string.Equals(current, status, StringComparison.Ordinal);
        if (unchanged)
        {
            return;
        }

        profile.OperationalStatus = CmmsVocabulary.ToPlantStatuses(status)[0];
        if (isNew)
        {
            await profiles.AddAsync(profile, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            profiles.Update(profile);
        }
    }
}
