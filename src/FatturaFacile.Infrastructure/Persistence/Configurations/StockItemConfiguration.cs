// <copyright file="StockItemConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="StockItem"/> to "stock_items".
/// </summary>
public sealed class StockItemConfiguration : IEntityTypeConfiguration<StockItem>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<StockItem> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("stock_items");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(i => i.TenantId);
        _ = builder.Property(i => i.CompanyId);
        _ = builder.Property(i => i.CategoryId).IsRequired();
        _ = builder.Property(i => i.ProductId);
        _ = builder.Property(i => i.Sku).HasMaxLength(StockItem.SkuMaxLength).IsRequired();
        _ = builder.Property(i => i.Name).HasMaxLength(StockItem.NameMaxLength).IsRequired();
        _ = builder.Property(i => i.Description);
        _ = builder.Property(i => i.BarcodeEan13).HasMaxLength(13);
        _ = builder.Property(i => i.BarcodeCustom).HasMaxLength(100);
        _ = builder.Property(i => i.Uom).HasMaxLength(20).IsRequired();
        _ = builder.Property(i => i.TrackingType).HasMaxLength(50).IsRequired();
        _ = builder.Property(i => i.ValuationMethod).HasMaxLength(50);
        _ = builder.Property(i => i.StandardCost).HasPrecision(18, 4);
        _ = builder.Property(i => i.CurrentMovingAverageCost).HasPrecision(18, 4);
        _ = builder.Property(i => i.WeightKg).HasPrecision(18, 3);
        _ = builder.Property(i => i.VolumeM3).HasPrecision(18, 5);
        _ = builder.Property(i => i.IsActive);
        _ = builder.Property(i => i.PickingStrategy).HasMaxLength(30);
        _ = builder.Property(i => i.ShelfLifeTrackingMode).HasMaxLength(30);
        _ = builder.Property(i => i.MinRemainingShelfLifeDays);
        _ = builder.Property(i => i.ExpiryBasis).HasMaxLength(30);
        _ = builder.Property(i => i.ShelfLifeDays);
        _ = builder.Property(i => i.DefaultMinResidualPercent).HasPrecision(5, 2);
        _ = builder.Property(i => i.AlertLeadDays);
        _ = builder.Property(i => i.NetWeightKg).HasPrecision(18, 3);
        _ = builder.Property(i => i.UnitsPerCarton);
        _ = builder.Property(i => i.CartonsPerPallet);
        _ = builder.Property(i => i.CartonTareKg).HasPrecision(18, 3);
        _ = builder.Property(i => i.PalletTareKg).HasPrecision(18, 3);
        _ = builder.Property(i => i.AbcClass).HasMaxLength(1);
        _ = builder.Property(i => i.AbcClassLocked);
        _ = builder.Property(i => i.AbcOverrideReason).HasMaxLength(500);
        _ = builder.Property(i => i.AbcClassifiedAt);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(i => i.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<StockItemCategory>().WithMany().HasForeignKey(i => i.CategoryId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasOne<CatalogProduct>().WithMany().HasForeignKey(i => i.ProductId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(i => i.CompanyId);
        _ = builder.HasIndex(i => new { i.TenantId, i.Sku });
        _ = builder.HasIndex(i => i.BarcodeEan13);
        _ = builder.HasIndex(i => i.BarcodeCustom);
        _ = builder.HasIndex(i => i.ProductId);
    }
}
