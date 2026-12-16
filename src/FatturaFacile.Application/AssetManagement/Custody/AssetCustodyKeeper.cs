// <copyright file="AssetCustodyKeeper.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.AssetManagement.Custody;

/// <summary>
/// Keeps the custody history of the assets (Laravel "AssetLifecycleService::assignCustodian"): the active custody of the asset is returned,
/// a new one is opened and the asset takes the custodian. Registration, transfer and the custodian route all go through it. Callers run
/// inside a transaction and save the changes.
/// </summary>
/// <param name="custodians">The custody records.</param>
/// <param name="assets">The assets.</param>
/// <param name="user">The acting user.</param>
/// <param name="clock">The clock.</param>
public sealed class AssetCustodyKeeper(IRepository<AssetCustodian> custodians, IRepository<ManagedAsset> assets, ICurrentUserService user, IDateTimeProvider clock)
{
    /// <summary>Gives an asset to a custodian.</summary>
    /// <param name="asset">The asset; its custodian is changed.</param>
    /// <param name="custodianUserId">The new custodian.</param>
    /// <param name="department">The department of the custodian.</param>
    /// <param name="persistAsset">Whether the asset is marked as changed (false when the caller does it, or the asset is new).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The new custody record.</returns>
    public Task<AssetCustodian> AssignAsync(ManagedAsset asset, Guid custodianUserId, string? department, bool persistAsset, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(asset);
        return AssignCoreAsync(asset, custodianUserId, department, persistAsset, cancellationToken);
    }

    private async Task<AssetCustodian> AssignCoreAsync(ManagedAsset asset, Guid custodianUserId, string? department, bool persistAsset, CancellationToken cancellationToken)
    {
        var now = clock.UtcNow;
        foreach (var active in await custodians.ListAsync(c => c.AssetId == asset.Id && c.Status == "active", cancellationToken).ConfigureAwait(false))
        {
            active.Status = "returned";
            active.ReturnedAt = now;
            custodians.Update(active);
        }

        var custody = new AssetCustodian
        {
            AssetId = asset.Id,
            CustodianUserId = custodianUserId,
            AssignedByUserId = user.UserId,
            Department = department,
            AssignedAt = now,
            ConditionOnCheckout = asset.Condition,
            Status = "active",
        };
        await custodians.AddAsync(custody, cancellationToken).ConfigureAwait(false);
        asset.CustodianUserId = custodianUserId;
        if (persistAsset)
        {
            assets.Update(asset);
        }

        return custody;
    }
}
