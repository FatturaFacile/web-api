// <copyright file="WarehouseBinConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="WarehouseBin"/> to "warehouse_bins".
/// </summary>
public sealed class WarehouseBinConfiguration : IEntityTypeConfiguration<WarehouseBin>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<WarehouseBin> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("warehouse_bins");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(b => b.TenantId);
        _ = builder.Property(b => b.WarehouseRackId).IsRequired();
        _ = builder.Property(b => b.Code).HasMaxLength(WarehouseBin.CodeMaxLength).IsRequired();
        _ = builder.Property(b => b.Barcode).HasMaxLength(WarehouseBin.BarcodeMaxLength).IsRequired();
        _ = builder.Property(b => b.BinType).HasMaxLength(30).IsRequired();
        _ = builder.Property(b => b.StorageType).HasMaxLength(30).IsRequired();
        _ = builder.Property(b => b.MaxQuantity).HasPrecision(18, 4);
        _ = builder.Property(b => b.MaxWeightKg).HasPrecision(18, 2);
        _ = builder.Property(b => b.MaxVolumeCbm).HasPrecision(18, 4);
        _ = builder.Property(b => b.MaxHandlingUnits);
        _ = builder.Property(b => b.IsLocked);
        _ = builder.Property(b => b.BlockReason).HasMaxLength(255);
        _ = builder.Property(b => b.PickSequence);
        _ = builder.Property(b => b.CoordX).HasPrecision(18, 2);
        _ = builder.Property(b => b.CoordY).HasPrecision(18, 2);
        _ = builder.Property(b => b.CoordZ).HasPrecision(18, 2);
        _ = builder.Property(b => b.LengthCm).HasPrecision(18, 2);
        _ = builder.Property(b => b.WidthCm).HasPrecision(18, 2);
        _ = builder.Property(b => b.HeightCm).HasPrecision(18, 2);
        _ = builder.Property(b => b.AllowMixedSkus);
        _ = builder.Property(b => b.AllowMixedLots);
        _ = builder.Property(b => b.MinTempC).HasPrecision(5, 1);
        _ = builder.Property(b => b.MaxTempC).HasPrecision(5, 1);
        _ = builder.Property(b => b.IsHazmatAllowed);
        _ = builder.Property(b => b.AbcVelocityClass).HasMaxLength(1);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(b => b.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<WarehouseRack>().WithMany().HasForeignKey(b => b.WarehouseRackId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(b => new { b.TenantId, b.Barcode });
        _ = builder.HasIndex(b => new { b.WarehouseRackId, b.Code });
    }
}
