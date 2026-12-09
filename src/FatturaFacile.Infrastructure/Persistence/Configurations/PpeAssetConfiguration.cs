// <copyright file="PpeAssetConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AdventureParks;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="PpeAsset"/> to the Laravel table "adv_ppe_assets".
/// </summary>
public sealed class PpeAssetConfiguration : IEntityTypeConfiguration<PpeAsset>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PpeAsset> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("adv_ppe_assets");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.SerialCode).HasMaxLength(PpeAsset.SerialCodeMaxLength).IsRequired();
        _ = builder.Property(e => e.Category).HasMaxLength(PpeCategories.MaxLength).IsRequired();
        _ = builder.Property(e => e.Size).HasMaxLength(PpeSizes.MaxLength).IsRequired();
        _ = builder.Property(e => e.MinHeightCm);
        _ = builder.Property(e => e.MaxHeightCm);
        _ = builder.Property(e => e.MinWeightKg);
        _ = builder.Property(e => e.MaxWeightKg);
        _ = builder.Property(e => e.Brand).HasMaxLength(PpeAsset.BrandMaxLength);
        _ = builder.Property(e => e.Model).HasMaxLength(PpeAsset.BrandMaxLength);
        _ = builder.Property(e => e.BatchNumber).HasMaxLength(PpeAsset.BatchNumberMaxLength);
        _ = builder.Property(e => e.PurchaseDate);
        _ = builder.Property(e => e.FirstUseDate);
        _ = builder.Property(e => e.ManufacturerMaxLifespanDate);
        _ = builder.Property(e => e.RentalCycleCount);
        _ = builder.Property(e => e.CumulativeUsageHours).HasPrecision(10, 2);
        _ = builder.Property(e => e.LastInspectionDate);
        _ = builder.Property(e => e.NextInspectionDueDate);
        _ = builder.Property(e => e.Status).HasMaxLength(PpeStatuses.MaxLength).IsRequired();
        _ = builder.Property(e => e.Notes);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.SerialCode }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.Category, e.Size, e.Status });
    }
}
