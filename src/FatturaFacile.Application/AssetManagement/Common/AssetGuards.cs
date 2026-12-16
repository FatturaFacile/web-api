// <copyright file="AssetGuards.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AssetManagement;

namespace FatturaFacile.Application.AssetManagement.Common;

/// <summary>The state rules the lifecycle operations check on an asset (Laravel "AssetLifecycleService::assertOpen" and "assertCapitalized").</summary>
public static class AssetGuards
{
    /// <summary>Refuses operations on an asset that is disposed, sold, retired or closed.</summary>
    /// <param name="asset">The asset.</param>
    /// <exception cref="Domain.Exceptions.BusinessRuleViolationException">The asset left the books.</exception>
    public static void EnsureOpen(ManagedAsset asset)
    {
        ArgumentNullException.ThrowIfNull(asset);
        if (AssetStatuses.ClosedStatuses.Contains(asset.Status, StringComparer.Ordinal))
        {
            throw AssetManagementErrors.AssetClosed(asset.AssetNumber, asset.Status);
        }
    }

    /// <summary>Refuses operations that need a capitalized asset.</summary>
    /// <param name="asset">The asset.</param>
    /// <exception cref="Domain.Exceptions.BusinessRuleViolationException">The asset is not capitalized.</exception>
    public static void EnsureCapitalized(ManagedAsset asset)
    {
        ArgumentNullException.ThrowIfNull(asset);
        if (!AssetStatuses.CapitalizedStatuses.Contains(asset.Status, StringComparer.Ordinal))
        {
            throw AssetManagementErrors.AssetNotCapitalized(asset.AssetNumber, asset.Status);
        }
    }

    /// <summary>Refuses changes to an asset that an approval workflow locks.</summary>
    /// <param name="asset">The asset.</param>
    /// <exception cref="Domain.Exceptions.BusinessRuleViolationException">The asset is locked.</exception>
    public static void EnsureUnlocked(ManagedAsset asset)
    {
        ArgumentNullException.ThrowIfNull(asset);
        if (asset.IsLocked)
        {
            throw AssetManagementErrors.AssetLocked(asset.AssetNumber);
        }
    }
}
