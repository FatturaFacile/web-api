// <copyright file="InventoryCostLayerConsumptionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="InventoryCostLayerConsumption"/> to "inventory_cost_layer_consumptions".
/// </summary>
public sealed class InventoryCostLayerConsumptionConfiguration : IEntityTypeConfiguration<InventoryCostLayerConsumption>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<InventoryCostLayerConsumption> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("inventory_cost_layer_consumptions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.LayerId).IsRequired();
        _ = builder.Property(e => e.StockItemId).IsRequired();
        _ = builder.Property(e => e.IssueMovementId).IsRequired();
        _ = builder.Property(e => e.Quantity).HasPrecision(14, 4);
        _ = builder.Property(e => e.UnitCost).HasPrecision(14, 4);
        _ = builder.Property(e => e.CogsAmount).HasPrecision(14, 2);
        _ = builder.Property(e => e.ConsumedAt).IsRequired();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<InventoryCostLayer>().WithMany().HasForeignKey(e => e.LayerId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(e => new { e.LayerId, e.ConsumedAt });
        _ = builder.HasIndex(e => e.IssueMovementId);
        _ = builder.HasIndex(e => e.StockItemId);
    }
}
