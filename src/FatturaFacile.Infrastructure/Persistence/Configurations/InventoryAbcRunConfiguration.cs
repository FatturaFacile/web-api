// <copyright file="InventoryAbcRunConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="InventoryAbcRun"/> to "inventory_abc_runs".
/// </summary>
public sealed class InventoryAbcRunConfiguration : IEntityTypeConfiguration<InventoryAbcRun>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<InventoryAbcRun> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("inventory_abc_runs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(r => r.TenantId);
        _ = builder.Property(r => r.CompanyId);
        _ = builder.Property(r => r.WarehouseId);
        _ = builder.Property(r => r.PeriodDays);
        _ = builder.Property(r => r.AShare).HasPrecision(5, 2);
        _ = builder.Property(r => r.BShare).HasPrecision(5, 2);
        _ = builder.Property(r => r.PeriodStart);
        _ = builder.Property(r => r.PeriodEnd);
        _ = builder.Property(r => r.TotalConsumptionValue).HasPrecision(18, 2);
        _ = builder.Property(r => r.ItemCount);
        _ = builder.Property(r => r.ClassACount);
        _ = builder.Property(r => r.ClassBCount);
        _ = builder.Property(r => r.ClassCCount);
        _ = builder.Property(r => r.Applied);
        _ = builder.Property(r => r.RunBy);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(r => r.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Warehouse>().WithMany().HasForeignKey(r => r.WarehouseId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(r => r.WarehouseId);
    }
}
