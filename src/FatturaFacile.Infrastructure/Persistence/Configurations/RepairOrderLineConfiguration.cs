// <copyright file="RepairOrderLineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="RepairOrderLine"/> to "repair_order_lines".
/// </summary>
public sealed class RepairOrderLineConfiguration : IEntityTypeConfiguration<RepairOrderLine>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<RepairOrderLine> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("repair_order_lines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(l => l.TenantId);
        _ = builder.Property(l => l.RepairOrderId).IsRequired();
        _ = builder.Property(l => l.StockItemId).IsRequired();
        _ = builder.Property(l => l.LotId);
        _ = builder.Property(l => l.Quantity).HasPrecision(18, 4);
        _ = builder.Property(l => l.UnitCost).HasPrecision(18, 4);
        _ = builder.Property(l => l.LineTotal).HasPrecision(18, 2);
        _ = builder.Property(l => l.StockMovementId);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(l => l.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<RepairOrder>().WithMany().HasForeignKey(l => l.RepairOrderId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<StockItem>().WithMany().HasForeignKey(l => l.StockItemId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(l => l.RepairOrderId);
    }
}
