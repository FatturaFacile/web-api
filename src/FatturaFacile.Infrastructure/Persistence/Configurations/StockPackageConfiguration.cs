// <copyright file="StockPackageConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="StockPackage"/> to "stock_packages".
/// </summary>
public sealed class StockPackageConfiguration : IEntityTypeConfiguration<StockPackage>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<StockPackage> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("stock_packages");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.StockPackingListId).IsRequired();
        _ = builder.Property(e => e.ParentPackageId);
        _ = builder.Property(e => e.PackageNumber).HasMaxLength(50).IsRequired();
        _ = builder.Property(e => e.PackageType).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.TareWeightKg).HasPrecision(18, 3);
        _ = builder.Property(e => e.NetWeightKg).HasPrecision(18, 3);
        _ = builder.Property(e => e.GrossWeightKg).HasPrecision(18, 3);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<StockPackingList>().WithMany().HasForeignKey(e => e.StockPackingListId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<StockPackage>().WithMany().HasForeignKey(e => e.ParentPackageId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(e => e.StockPackingListId);
    }
}
