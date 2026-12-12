// <copyright file="StockValuationSnapshotConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="StockValuationSnapshot"/> to "stock_valuation_snapshots".
/// </summary>
public sealed class StockValuationSnapshotConfiguration : IEntityTypeConfiguration<StockValuationSnapshot>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<StockValuationSnapshot> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("stock_valuation_snapshots");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(s => s.TenantId);
        _ = builder.Property(s => s.CompanyId);
        _ = builder.Property(s => s.WarehouseId).IsRequired();
        _ = builder.Property(s => s.StockItemId).IsRequired();
        _ = builder.Property(s => s.SnapshotDate).IsRequired();
        _ = builder.Property(s => s.ValuationMethod).HasMaxLength(StockValuationSnapshot.MethodMaxLength).IsRequired();
        _ = builder.Property(s => s.QuantityOnHand).HasPrecision(18, 4);
        _ = builder.Property(s => s.UnitCost).HasPrecision(18, 4);
        _ = builder.Property(s => s.TotalValuation).HasPrecision(18, 2);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(s => s.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Warehouse>().WithMany().HasForeignKey(s => s.WarehouseId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<StockItem>().WithMany().HasForeignKey(s => s.StockItemId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(s => new { s.WarehouseId, s.StockItemId, s.SnapshotDate }).IsUnique();
    }
}
