// <copyright file="InventoryAbcRunItemConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="InventoryAbcRunItem"/> to "inventory_abc_run_items".
/// </summary>
public sealed class InventoryAbcRunItemConfiguration : IEntityTypeConfiguration<InventoryAbcRunItem>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<InventoryAbcRunItem> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("inventory_abc_run_items");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(i => i.TenantId);
        _ = builder.Property(i => i.InventoryAbcRunId).IsRequired();
        _ = builder.Property(i => i.StockItemId).IsRequired();
        _ = builder.Property(i => i.Rank);
        _ = builder.Property(i => i.ConsumptionValue).HasPrecision(18, 2);
        _ = builder.Property(i => i.CumulativeShare).HasPrecision(7, 2);
        _ = builder.Property(i => i.AbcClass).HasMaxLength(1).IsRequired();
        _ = builder.Property(i => i.PreviousClass).HasMaxLength(1);
        _ = builder.Property(i => i.IsManualOverride);
        _ = builder.Property(i => i.IsNewItem);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(i => i.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<InventoryAbcRun>().WithMany().HasForeignKey(i => i.InventoryAbcRunId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<StockItem>().WithMany().HasForeignKey(i => i.StockItemId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(i => new { i.InventoryAbcRunId, i.AbcClass });
    }
}
