// <copyright file="DockSchedulingDockConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DockScheduling;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="DockSchedulingDock"/>.</summary>
public sealed class DockSchedulingDockConfiguration : IEntityTypeConfiguration<DockSchedulingDock>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<DockSchedulingDock> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("dock_scheduling_docks");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.DockDoorId);
        _ = builder.Property(e => e.DockType).HasMaxLength(30);
        _ = builder.Property(e => e.HourlyCapacityPallets);
        _ = builder.Property(e => e.RequiredEquipment);
        _ = builder.Property(e => e.OperatingHours);
        _ = builder.Property(e => e.SlotRules);
        _ = builder.Property(e => e.MaxVehicleLengthM).HasPrecision(6, 2);
        _ = builder.Property(e => e.LockVersion).IsConcurrencyToken();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.DockDoorId }).IsUnique();
    }
}
