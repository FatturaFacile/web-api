// <copyright file="AssetMeterReadingConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="AssetMeterReading"/> to the Laravel table "eam_asset_meter_readings".</summary>
public sealed class AssetMeterReadingConfiguration : IEntityTypeConfiguration<AssetMeterReading>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AssetMeterReading> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("eam_asset_meter_readings");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.AssetId).IsRequired();
        _ = builder.Property(e => e.MeterCode).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.ReadingValue).HasPrecision(15, 2);
        _ = builder.Property(e => e.ReadAt);
        _ = builder.Property(e => e.Source).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.RecordedByUserId);
        _ = builder.Property(e => e.Notes).HasMaxLength(2000);
        _ = builder.Property(e => e.Delta).HasPrecision(15, 2);
        _ = builder.Property(e => e.ExternalReference).HasMaxLength(120);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<ManagedAsset>().WithMany().HasForeignKey(e => e.AssetId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.AssetId, e.MeterCode, e.ReadAt });
        _ = builder.HasIndex(e => new { e.TenantId, e.AssetId, e.ExternalReference }).IsUnique().HasFilter("external_reference IS NOT NULL AND deleted_at IS NULL");
    }
}
