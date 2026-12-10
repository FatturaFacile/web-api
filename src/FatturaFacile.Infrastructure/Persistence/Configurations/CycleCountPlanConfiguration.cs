// <copyright file="CycleCountPlanConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="CycleCountPlan"/> to "cycle_count_plans".
/// </summary>
public sealed class CycleCountPlanConfiguration : IEntityTypeConfiguration<CycleCountPlan>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CycleCountPlan> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("cycle_count_plans");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(p => p.TenantId);
        _ = builder.Property(p => p.WarehouseId).IsRequired();
        _ = builder.Property(p => p.WarehouseZoneId);
        _ = builder.Property(p => p.Name).HasMaxLength(CycleCountPlan.NameMaxLength).IsRequired();
        _ = builder.Property(p => p.AbcClass).HasMaxLength(1);
        _ = builder.Property(p => p.IntervalDays);
        _ = builder.Property(p => p.FreezesStock);
        _ = builder.Property(p => p.IsActive);
        _ = builder.Property(p => p.LastRunAt);
        _ = builder.Property(p => p.NextRunOn);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(p => p.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Warehouse>().WithMany().HasForeignKey(p => p.WarehouseId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<WarehouseZone>().WithMany().HasForeignKey(p => p.WarehouseZoneId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(p => new { p.TenantId, p.WarehouseId });
    }
}
