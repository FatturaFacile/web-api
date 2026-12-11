// <copyright file="StockReorderRuleConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="StockReorderRule"/> to "stock_reorder_rules".
/// </summary>
public sealed class StockReorderRuleConfiguration : IEntityTypeConfiguration<StockReorderRule>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<StockReorderRule> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("stock_reorder_rules");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(r => r.TenantId);
        _ = builder.Property(r => r.CompanyId);
        _ = builder.Property(r => r.WarehouseId).IsRequired();
        _ = builder.Property(r => r.StockItemId).IsRequired();
        _ = builder.Property(r => r.MinStockLevel).HasPrecision(18, 4);
        _ = builder.Property(r => r.ReorderPoint).HasPrecision(18, 4);
        _ = builder.Property(r => r.MaxStockLevel).HasPrecision(18, 4);
        _ = builder.Property(r => r.EconomicOrderQuantity).HasPrecision(18, 4);
        _ = builder.Property(r => r.LeadTimeDays);
        _ = builder.Property(r => r.PreferredSupplierId);
        _ = builder.Property(r => r.AutoTriggerRequisition);
        _ = builder.Property(r => r.BelowMinimumSince);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(r => r.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Warehouse>().WithMany().HasForeignKey(r => r.WarehouseId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<StockItem>().WithMany().HasForeignKey(r => r.StockItemId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Contact>().WithMany().HasForeignKey(r => r.PreferredSupplierId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(r => new { r.WarehouseId, r.StockItemId });
    }
}
