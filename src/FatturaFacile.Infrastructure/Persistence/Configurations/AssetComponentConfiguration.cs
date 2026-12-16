// <copyright file="AssetComponentConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="AssetComponent"/> to the Laravel table "eam_asset_components".</summary>
public sealed class AssetComponentConfiguration : IEntityTypeConfiguration<AssetComponent>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AssetComponent> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("eam_asset_components");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ParentAssetId).IsRequired();
        _ = builder.Property(e => e.ComponentAssetId);
        _ = builder.Property(e => e.ComponentCode).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(150).IsRequired();
        _ = builder.Property(e => e.SerialNumber).HasMaxLength(100);
        _ = builder.Property(e => e.CostAllocation).HasPrecision(15, 2);
        _ = builder.Property(e => e.UsefulLifeMonths);
        _ = builder.Property(e => e.Condition).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.InstalledDate);
        _ = builder.Property(e => e.MetadataJson);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<ManagedAsset>().WithMany().HasForeignKey(e => e.ParentAssetId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.ParentAssetId, e.Status });
        _ = builder.HasIndex(e => new { e.TenantId, e.ParentAssetId, e.ComponentCode });
    }
}
