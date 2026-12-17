// <copyright file="CmmsAssetDetailConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Cmms;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CmmsAssetDetail"/>.</summary>
public sealed class CmmsAssetDetailConfiguration : IEntityTypeConfiguration<CmmsAssetDetail>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CmmsAssetDetail> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("cmms_asset_details");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.AssetId).IsRequired();
        _ = builder.Property(e => e.ManufactureYear);
        _ = builder.Property(e => e.InstallationDate);
        _ = builder.Property(e => e.Location).HasMaxLength(200);
        _ = builder.Property(e => e.Department).HasMaxLength(160);
        _ = builder.Property(e => e.MeterType).HasMaxLength(30);
        _ = builder.Property(e => e.MeterUnit).HasMaxLength(30);
        _ = builder.Property(e => e.OperatingHoursPerDay).HasPrecision(5, 2);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<ManagedAsset>().WithMany().HasForeignKey(e => e.AssetId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.AssetId).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
