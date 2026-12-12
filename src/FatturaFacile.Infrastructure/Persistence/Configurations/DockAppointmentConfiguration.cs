// <copyright file="DockAppointmentConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Wms;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="DockAppointment"/> to the Laravel table "wms_dock_appointments".
/// </summary>
public sealed class DockAppointmentConfiguration : IEntityTypeConfiguration<DockAppointment>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<DockAppointment> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("wms_dock_appointments");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.DockDoorId).IsRequired();
        _ = builder.Property(e => e.WarehouseId).IsRequired();
        _ = builder.Property(e => e.CarrierName).HasMaxLength(DockAppointment.CarrierNameMaxLength).IsRequired();
        _ = builder.Property(e => e.Reference).HasMaxLength(DockAppointment.ReferenceMaxLength);
        _ = builder.Property(e => e.Direction).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.StartsAt);
        _ = builder.Property(e => e.EndsAt);
        _ = builder.Property(e => e.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.CheckedInAt);
        _ = builder.Property(e => e.CompletedAt);
        _ = builder.Property(e => e.CrossDockOrderId);
        _ = builder.Property(e => e.Notes);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<DockDoor>().WithMany().HasForeignKey(e => e.DockDoorId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.DockDoorId, e.Status, e.StartsAt });
        _ = builder.HasIndex(e => new { e.TenantId, e.WarehouseId, e.StartsAt });
        _ = builder.HasIndex(e => e.CompanyId);
    }
}
