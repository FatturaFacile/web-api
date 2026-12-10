// <copyright file="ManifestEntryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Mobile;

namespace FatturaFacile.Application.Mobile.Devices;

/// <summary>
/// What a device holds offline for one entity.
/// </summary>
/// <param name="Id">The manifest.</param>
/// <param name="MobileDeviceSessionId">The device that reported it.</param>
/// <param name="EntityName">The entity.</param>
/// <param name="LastSyncedAt">When the entity was last synced.</param>
/// <param name="RecordCount">How many records the device holds.</param>
/// <param name="StorageBytes">How many bytes the device uses.</param>
public sealed record ManifestEntryDto(Guid Id, Guid MobileDeviceSessionId, string EntityName, DateTime? LastSyncedAt, int RecordCount, long StorageBytes)
{
    /// <summary>Builds the answer from a manifest.</summary>
    /// <param name="manifest">The manifest.</param>
    /// <returns>The answer.</returns>
    public static ManifestEntryDto From(MobileOfflineCacheManifest manifest)
    {
        ArgumentNullException.ThrowIfNull(manifest);
        return new ManifestEntryDto(manifest.Id, manifest.MobileDeviceSessionId, manifest.EntityName, manifest.LastSyncedAt, manifest.RecordCount, manifest.StorageBytes);
    }
}
