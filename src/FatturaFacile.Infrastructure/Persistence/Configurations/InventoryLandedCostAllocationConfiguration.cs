// <copyright file="InventoryLandedCostAllocationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="InventoryLandedCostAllocation"/> to "inventory_landed_cost_allocations".
/// </summary>
public sealed class InventoryLandedCostAllocationConfiguration : IEntityTypeConfiguration<InventoryLandedCostAllocation>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<InventoryLandedCostAllocation> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("inventory_landed_cost_allocations");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.DocumentId).IsRequired();
        _ = builder.Property(e => e.PurchaseReceiptId).IsRequired();
        _ = builder.Property(e => e.StockItemId).IsRequired();
        _ = builder.Property(e => e.LotId);
        _ = builder.Property(e => e.CostLayerId).IsRequired();
        _ = builder.Property(e => e.ValuationMethod).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.BasisValue).HasPrecision(24, 6);
        _ = builder.Property(e => e.AllocatedAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.ToInventoryAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.ToCogsAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.ToVarianceAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.LayerUnitUplift).HasPrecision(18, 4);
        _ = builder.Property(e => e.AverageCostUplift).HasPrecision(18, 4);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<InventoryLandedCostDocument>().WithMany().HasForeignKey(e => e.DocumentId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.DocumentId);
        _ = builder.HasIndex(e => e.CostLayerId);
    }
}
