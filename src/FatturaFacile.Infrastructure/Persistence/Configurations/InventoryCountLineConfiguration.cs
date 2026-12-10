// <copyright file="InventoryCountLineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="InventoryCountLine"/> to "inventory_count_lines".
/// </summary>
public sealed class InventoryCountLineConfiguration : IEntityTypeConfiguration<InventoryCountLine>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<InventoryCountLine> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("inventory_count_lines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(l => l.TenantId);
        _ = builder.Property(l => l.InventoryCountSessionId).IsRequired();
        _ = builder.Property(l => l.WarehouseBinId).IsRequired();
        _ = builder.Property(l => l.StockItemId).IsRequired();
        _ = builder.Property(l => l.LotId);
        _ = builder.Property(l => l.SystemQuantity).HasPrecision(18, 4);
        _ = builder.Property(l => l.UnitCost).HasPrecision(18, 6);
        _ = builder.Property(l => l.SystemValue).HasPrecision(18, 2);
        _ = builder.Property(l => l.CountedQuantity).HasPrecision(18, 4);
        _ = builder.Property(l => l.DiscrepancyQuantity).HasPrecision(18, 4);
        _ = builder.Property(l => l.DiscrepancyValuation).HasPrecision(18, 2);
        _ = builder.Property(l => l.VariancePercentage).HasPrecision(12, 2);
        _ = builder.Property(l => l.FirstCountedQuantity).HasPrecision(18, 4);
        _ = builder.Property(l => l.RecountCount);
        _ = builder.Property(l => l.RecountRequired);
        _ = builder.Property(l => l.RecountReason).HasMaxLength(255);
        _ = builder.Property(l => l.RecountRequestedAt);
        _ = builder.Property(l => l.CountNotes).HasMaxLength(2000);
        _ = builder.Property(l => l.CountedByUserId);
        _ = builder.Property(l => l.CountedAt);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(l => l.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<InventoryCountSession>().WithMany().HasForeignKey(l => l.InventoryCountSessionId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<WarehouseBin>().WithMany().HasForeignKey(l => l.WarehouseBinId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasOne<StockItem>().WithMany().HasForeignKey(l => l.StockItemId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasOne<StockLot>().WithMany().HasForeignKey(l => l.LotId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(l => l.InventoryCountSessionId);
    }
}
