// <copyright file="InventoryPeriodClosingLineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="InventoryPeriodClosingLine"/> to "inventory_period_closing_lines".
/// </summary>
public sealed class InventoryPeriodClosingLineConfiguration : IEntityTypeConfiguration<InventoryPeriodClosingLine>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<InventoryPeriodClosingLine> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("inventory_period_closing_lines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(l => l.TenantId);
        _ = builder.Property(l => l.InventoryPeriodClosingId).IsRequired();
        _ = builder.Property(l => l.StockItemId).IsRequired();
        _ = builder.Property(l => l.ValuationMethod).HasMaxLength(50).IsRequired();
        _ = builder.Property(l => l.QuantityOnHand).HasPrecision(18, 4);
        _ = builder.Property(l => l.UnitCost).HasPrecision(18, 4);
        _ = builder.Property(l => l.TotalValuation).HasPrecision(18, 2);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(l => l.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<InventoryPeriodClosing>().WithMany().HasForeignKey(l => l.InventoryPeriodClosingId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<StockItem>().WithMany().HasForeignKey(l => l.StockItemId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(l => l.InventoryPeriodClosingId);
    }
}
