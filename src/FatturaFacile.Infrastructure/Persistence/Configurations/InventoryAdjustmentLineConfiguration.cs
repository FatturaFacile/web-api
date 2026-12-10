// <copyright file="InventoryAdjustmentLineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="InventoryAdjustmentLine"/> to "inventory_adjustment_lines".
/// </summary>
public sealed class InventoryAdjustmentLineConfiguration : IEntityTypeConfiguration<InventoryAdjustmentLine>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<InventoryAdjustmentLine> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("inventory_adjustment_lines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(l => l.TenantId);
        _ = builder.Property(l => l.InventoryAdjustmentId).IsRequired();
        _ = builder.Property(l => l.StockItemId).IsRequired();
        _ = builder.Property(l => l.WarehouseBinId).IsRequired();
        _ = builder.Property(l => l.QuantityDelta).HasPrecision(18, 4);
        _ = builder.Property(l => l.UnitCost).HasPrecision(18, 4);
        _ = builder.Property(l => l.LotId);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(l => l.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<InventoryAdjustment>().WithMany().HasForeignKey(l => l.InventoryAdjustmentId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<StockItem>().WithMany().HasForeignKey(l => l.StockItemId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasOne<WarehouseBin>().WithMany().HasForeignKey(l => l.WarehouseBinId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasOne<StockLot>().WithMany().HasForeignKey(l => l.LotId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(l => l.InventoryAdjustmentId);
    }
}
