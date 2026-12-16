// <copyright file="ManufacturingItemConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Manufacturing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ManufacturingItem"/> to mfg_items.</summary>
public sealed class ManufacturingItemConfiguration : IEntityTypeConfiguration<ManufacturingItem>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ManufacturingItem> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("mfg_items");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ItemCode).HasMaxLength(50).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(200).IsRequired();
        _ = builder.Property(e => e.Description).HasMaxLength(5000);
        _ = builder.Property(e => e.ItemType).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.ProcurementType).HasMaxLength(20);
        _ = builder.Property(e => e.Uom).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.OriginStatus).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.StockItemId);
        _ = builder.Property(e => e.ProductId);
        _ = builder.Property(e => e.DefaultBomId);
        _ = builder.Property(e => e.DefaultRoutingId);
        _ = builder.Property(e => e.DefaultWarehouseId);
        _ = builder.Property(e => e.LeadTimeDays);
        _ = builder.Property(e => e.IsActive);
        _ = builder.Property(e => e.StandardCostRolledUpAt);
        _ = builder.Property(e => e.StandardCost).HasPrecision(18, 4);
        _ = builder.Property(e => e.CurrentCost).HasPrecision(18, 4);
        _ = builder.Property(e => e.StandardMaterialCost).HasPrecision(18, 4);
        _ = builder.Property(e => e.StandardLaborCost).HasPrecision(18, 4);
        _ = builder.Property(e => e.StandardOverheadCost).HasPrecision(18, 4);
        _ = builder.Property(e => e.StandardSubcontractCost).HasPrecision(18, 4);
        _ = builder.Property(e => e.SafetyStock).HasPrecision(18, 4);
        _ = builder.Property(e => e.MinLotSize).HasPrecision(18, 4);
        _ = builder.Property(e => e.MaxLotSize).HasPrecision(18, 4);
        _ = builder.Property(e => e.LotSizeMultiple).HasPrecision(18, 4);
        _ = builder.Property(e => e.ExwPrice).HasPrecision(18, 4);
        _ = builder.Ignore(e => e.EffectiveProcurementType);
        _ = builder.Ignore(e => e.StandardUnitCost);
        _ = builder.HasIndex(e => new { e.TenantId, e.ItemCode }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
