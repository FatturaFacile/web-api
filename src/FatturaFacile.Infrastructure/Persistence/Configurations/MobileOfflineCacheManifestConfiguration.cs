// <copyright file="MobileOfflineCacheManifestConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Mobile;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps the offline cache manifests of the devices (table "mobile_offline_cache_manifests").
/// </summary>
public sealed class MobileOfflineCacheManifestConfiguration : IEntityTypeConfiguration<MobileOfflineCacheManifest>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<MobileOfflineCacheManifest> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("mobile_offline_cache_manifests");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.MobileDeviceSessionId);
        _ = builder.Property(e => e.EntityName).HasMaxLength(MobileOfflineCacheManifest.EntityNameMaxLength).IsRequired();
        _ = builder.Property(e => e.LastSyncedAt);
        _ = builder.Property(e => e.RecordCount);
        _ = builder.Property(e => e.StorageBytes);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<MobileDeviceSession>().WithMany().HasForeignKey(e => e.MobileDeviceSessionId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.MobileDeviceSessionId, e.EntityName }).HasDatabaseName("mocm_device_entity_idx");
    }
}
