// <copyright file="InventoryProfitLotConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.GroupConsolidation;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="InventoryProfitLot"/> to "cons_inventory_lots".</summary>
public sealed class InventoryProfitLotConfiguration : IEntityTypeConfiguration<InventoryProfitLot>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<InventoryProfitLot> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("cons_inventory_lots");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.PerimeterId);
        _ = builder.Property(e => e.SellerNodeId);
        _ = builder.Property(e => e.BuyerNodeId);
        _ = builder.Property(e => e.UsefulLifeYears);
        _ = builder.Property(e => e.Kind).HasMaxLength(12).IsRequired();
        _ = builder.Property(e => e.Source).HasMaxLength(14).IsRequired();
        _ = builder.Property(e => e.ItemReference).HasMaxLength(160).IsRequired();
        _ = builder.Property(e => e.LotReference).HasMaxLength(160);
        _ = builder.Property(e => e.OriginalQuantity).HasPrecision(18, 4);
        _ = builder.Property(e => e.RemainingQuantity).HasPrecision(18, 4);
        _ = builder.Property(e => e.UnitTransferPrice).HasPrecision(18, 4);
        _ = builder.Property(e => e.RemainingValue).HasPrecision(18, 4);
        _ = builder.Property(e => e.SellerCarryingValue).HasPrecision(18, 4);
        _ = builder.Property(e => e.UpiAmount).HasPrecision(18, 4);
        _ = builder.Property(e => e.DtaAmount).HasPrecision(18, 4);
        _ = builder.Property(e => e.DepreciationAdjustment).HasPrecision(18, 4);
        _ = builder.Property(e => e.SellerMarginPct).HasPrecision(7, 4);
        _ = builder.Property(e => e.BuyerTaxRatePct).HasPrecision(7, 4);
        _ = builder.Property(e => e.YearsElapsed).HasPrecision(6, 2);
        _ = builder.HasOne<GroupPerimeter>().WithMany().HasForeignKey(e => e.PerimeterId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.PerimeterId });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
