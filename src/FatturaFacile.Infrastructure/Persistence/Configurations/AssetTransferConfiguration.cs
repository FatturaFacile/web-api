// <copyright file="AssetTransferConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="AssetTransfer"/> to the Laravel table "eam_asset_transfers".</summary>
public sealed class AssetTransferConfiguration : IEntityTypeConfiguration<AssetTransfer>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AssetTransfer> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("eam_asset_transfers");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.AssetId).IsRequired();
        _ = builder.Property(e => e.TransferNumber).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.FromLocationId);
        _ = builder.Property(e => e.ToLocationId);
        _ = builder.Property(e => e.FromCustodianId);
        _ = builder.Property(e => e.ToCustodianId);
        _ = builder.Property(e => e.FromProjectId);
        _ = builder.Property(e => e.ToProjectId);
        _ = builder.Property(e => e.FromCostCenterId);
        _ = builder.Property(e => e.ToCostCenterId);
        _ = builder.Property(e => e.TransferDate);
        _ = builder.Property(e => e.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Reason).HasMaxLength(1000);
        _ = builder.Property(e => e.IsLocked);
        _ = builder.Property(e => e.CompletedAt);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<ManagedAsset>().WithMany().HasForeignKey(e => e.AssetId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.TransferNumber }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.AssetId });
    }
}
