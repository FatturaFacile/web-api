// <copyright file="InventoryCostLayerConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="InventoryCostLayer"/> to "inventory_cost_layers".
/// </summary>
public sealed class InventoryCostLayerConfiguration : IEntityTypeConfiguration<InventoryCostLayer>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<InventoryCostLayer> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("inventory_cost_layers");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Ignore(e => e.EffectiveUnitCost);
        _ = builder.Ignore(e => e.ConsumedQuantity);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.StockItemId).IsRequired();
        _ = builder.Property(e => e.WarehouseId);
        _ = builder.Property(e => e.LotId);
        _ = builder.Property(e => e.SourceMovementId);
        _ = builder.Property(e => e.SourceType).HasMaxLength(50).IsRequired();
        _ = builder.Property(e => e.ReceiptId);
        _ = builder.Property(e => e.ReceivedAt).IsRequired();
        _ = builder.Property(e => e.LayerSequence);
        _ = builder.Property(e => e.OriginalQuantity).HasPrecision(14, 4);
        _ = builder.Property(e => e.RemainingQuantity).HasPrecision(14, 4);
        _ = builder.Property(e => e.UnitCost).HasPrecision(14, 4);
        _ = builder.Property(e => e.LandedCostUnit).HasPrecision(14, 4);
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<StockItem>().WithMany().HasForeignKey(e => e.StockItemId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(e => new { e.StockItemId, e.ReceivedAt });
        _ = builder.HasIndex(e => new { e.TenantId, e.StockItemId, e.RemainingQuantity });
        _ = builder.HasIndex(e => e.SourceMovementId);
        _ = builder.HasIndex(e => e.ReceiptId);
    }
}
