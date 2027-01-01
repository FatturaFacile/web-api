// <copyright file="SafetyStockCalculationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.InventoryOptimization;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.InventoryOptimization;

/// <summary>Mapping of <see cref="SafetyStockCalculation"/>.</summary>
public sealed class SafetyStockCalculationConfiguration : IEntityTypeConfiguration<SafetyStockCalculation>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SafetyStockCalculation> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("inventory_safety_stock_calculations");
        _ = builder.HasKey(e => e.Id);
        _ = builder.Property(e => e.Id).ValueGeneratedNever();
        _ = builder.Property(e => e.ItemSku).HasMaxLength(100).IsRequired();
        _ = builder.Property(e => e.ItemName).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.CombinedQuadrant).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.LeadTimeSource).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.SuggestedAction).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.SafetyStockQty).HasPrecision(18, 4);
        _ = builder.Property(e => e.ReorderPointQty).HasPrecision(18, 4);
        _ = builder.Property(e => e.EconomicOrderQuantity).HasPrecision(18, 4);
        _ = builder.Property(e => e.AnnualDemand).HasPrecision(18, 4);
        _ = builder.Property(e => e.OrderingCost).HasPrecision(18, 4);
        _ = builder.Property(e => e.UnitHoldingCost).HasPrecision(18, 4);
        _ = builder.Property(e => e.UnitCost).HasPrecision(18, 4);
        _ = builder.Property(e => e.CurrentStockQty).HasPrecision(18, 4);
        _ = builder.Property(e => e.AvailableStockQty).HasPrecision(18, 4);
        _ = builder.Property(e => e.NeededQty).HasPrecision(18, 4);
        _ = builder.Property(e => e.SuggestedPoQty).HasPrecision(18, 4);
        _ = builder.HasIndex(e => new { e.TenantId, e.WarehouseId, e.CalculationDate });
        _ = builder.HasIndex(e => new { e.TenantId, e.StockItemId });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
