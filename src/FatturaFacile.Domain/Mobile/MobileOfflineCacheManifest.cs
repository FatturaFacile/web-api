// <copyright file="MobileOfflineCacheManifest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Mobile;

/// <summary>
/// What a device reports to hold offline for one entity (table "mobile_offline_cache_manifests"), so that the server can plan the
/// incremental syncs.
/// </summary>
public sealed class MobileOfflineCacheManifest : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The longest entity name.</summary>
    public const int EntityNameMaxLength = 60;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the device that reported the manifest.</summary>
    public Guid MobileDeviceSessionId { get; set; }

    /// <summary>Gets or sets the entity held offline.</summary>
    public string EntityName { get; set; } = string.Empty;

    /// <summary>Gets or sets when the entity was last synced.</summary>
    public DateTime? LastSyncedAt { get; set; }

    /// <summary>Gets or sets how many records the device holds.</summary>
    public int RecordCount { get; set; }

    /// <summary>Gets or sets how many bytes the device uses.</summary>
    public long StorageBytes { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
