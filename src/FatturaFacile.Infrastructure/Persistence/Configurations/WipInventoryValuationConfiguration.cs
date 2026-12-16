// <copyright file="WipInventoryValuationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.IndustrialCosting;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="WipInventoryValuation"/> to the Laravel table "wip_inventory_valuations".</summary>
public sealed class WipInventoryValuationConfiguration : IEntityTypeConfiguration<WipInventoryValuation>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<WipInventoryValuation> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("wip_inventory_valuations");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.AccountingStandard).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.ProductLabel).HasMaxLength(160);
        _ = builder.Property(e => e.ItemType).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Quantity).HasPrecision(18, 6);
        _ = builder.Property(e => e.CompletionPercentage).HasPrecision(9, 4);
        _ = builder.Property(e => e.DirectCostComponent).HasPrecision(18, 4);
        _ = builder.Property(e => e.IndirectIndustrialOverheadComponent).HasPrecision(18, 4);
        _ = builder.Property(e => e.ExcludedSubActivityCost).HasPrecision(18, 4);
        _ = builder.Property(e => e.ExcludedAdminCommercialCost).HasPrecision(18, 4);
        _ = builder.Property(e => e.UnitValuation).HasPrecision(18, 6);
        _ = builder.Property(e => e.TotalValuation).HasPrecision(18, 4);
        _ = builder.Property(e => e.FiscalYear);
        _ = builder.Property(e => e.PeriodMonth);
        _ = builder.Property(e => e.WarehouseId);
        _ = builder.Property(e => e.ProductId);
        _ = builder.Property(e => e.ExportedAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.FiscalYear, e.PeriodMonth, e.AccountingStandard });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
