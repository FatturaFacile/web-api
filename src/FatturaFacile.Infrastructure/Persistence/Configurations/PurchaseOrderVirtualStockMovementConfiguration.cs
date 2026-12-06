// <copyright file="PurchaseOrderVirtualStockMovementConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="PurchaseOrderVirtualStockMovement"/> to "purchase_order_virtual_stock_movements".
/// </summary>
public sealed class PurchaseOrderVirtualStockMovementConfiguration : IEntityTypeConfiguration<PurchaseOrderVirtualStockMovement>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PurchaseOrderVirtualStockMovement> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("purchase_order_virtual_stock_movements");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(m => m.TenantId);
        _ = builder.Property(m => m.DropshipId).HasColumnName("purchase_order_dropship_id").IsRequired();
        _ = builder.Property(m => m.PurchaseOrderLineId).IsRequired();
        _ = builder.Property(m => m.Direction).HasMaxLength(10).IsRequired();
        _ = builder.Property(m => m.QuantityBase).HasPrecision(18, 4);
        _ = builder.Property(m => m.BaseUom).HasMaxLength(20);
        _ = builder.Property(m => m.UnitCostBase).HasPrecision(18, 6);
        _ = builder.Property(m => m.ValuedAmount).HasPrecision(18, 2);
        _ = builder.Property(m => m.MovedAt);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(m => m.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<PurchaseOrderDropship>().WithMany().HasForeignKey(m => m.DropshipId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<PurchaseOrderLine>().WithMany().HasForeignKey(m => m.PurchaseOrderLineId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(m => m.DropshipId);
    }
}
