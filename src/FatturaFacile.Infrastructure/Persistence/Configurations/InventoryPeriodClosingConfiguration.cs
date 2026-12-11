// <copyright file="InventoryPeriodClosingConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="InventoryPeriodClosing"/> to "inventory_period_closings".
/// </summary>
public sealed class InventoryPeriodClosingConfiguration : IEntityTypeConfiguration<InventoryPeriodClosing>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<InventoryPeriodClosing> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("inventory_period_closings");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(c => c.TenantId);
        _ = builder.Property(c => c.CompanyId);
        _ = builder.Property(c => c.WarehouseId).IsRequired();
        _ = builder.Property(c => c.Period).HasMaxLength(InventoryPeriodClosing.PeriodLength).IsRequired();
        _ = builder.Property(c => c.PeriodStart);
        _ = builder.Property(c => c.PeriodEnd);
        _ = builder.Property(c => c.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(c => c.AccountingStandard).HasMaxLength(20).IsRequired();
        _ = builder.Property(c => c.ItemsCount);
        _ = builder.Property(c => c.TotalQuantity).HasPrecision(18, 4);
        _ = builder.Property(c => c.TotalValuation).HasPrecision(18, 2);
        _ = builder.Property(c => c.GlInventoryBalance).HasPrecision(18, 2);
        _ = builder.Property(c => c.GlAdjustment).HasPrecision(18, 2);
        _ = builder.Property(c => c.JournalEntryId);
        _ = builder.Property(c => c.Version);
        _ = builder.Property(c => c.ClosedBy);
        _ = builder.Property(c => c.ClosedAt);
        _ = builder.Property(c => c.ReopenedBy);
        _ = builder.Property(c => c.ReopenedAt);
        _ = builder.Property(c => c.ReopenReason).HasMaxLength(InventoryPeriodClosing.ReasonMaxLength);
        _ = builder.Ignore(c => c.IsClosed);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(c => c.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Warehouse>().WithMany().HasForeignKey(c => c.WarehouseId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(c => new { c.TenantId, c.WarehouseId, c.Period });
        _ = builder.HasIndex(c => new { c.TenantId, c.Period, c.Status });
    }
}
