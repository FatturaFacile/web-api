// <copyright file="StockPackageItemConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="StockPackageItem"/> to "stock_package_items".
/// </summary>
public sealed class StockPackageItemConfiguration : IEntityTypeConfiguration<StockPackageItem>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<StockPackageItem> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("stock_package_items");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.StockPackageId).IsRequired();
        _ = builder.Property(e => e.StockItemId).IsRequired();
        _ = builder.Property(e => e.LotId);
        _ = builder.Property(e => e.Quantity).HasPrecision(18, 4);
        _ = builder.Property(e => e.NetWeightKg).HasPrecision(18, 3);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<StockPackage>().WithMany().HasForeignKey(e => e.StockPackageId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<StockItem>().WithMany().HasForeignKey(e => e.StockItemId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasOne<StockLot>().WithMany().HasForeignKey(e => e.LotId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(e => e.StockPackageId);
    }
}
