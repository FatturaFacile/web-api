// <copyright file="CrossDockOrderConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Wms;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="CrossDockOrder"/> to "wms_cross_dock_orders".
/// </summary>
public sealed class CrossDockOrderConfiguration : IEntityTypeConfiguration<CrossDockOrder>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CrossDockOrder> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("wms_cross_dock_orders");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.LockVersion).IsConcurrencyToken();
        _ = builder.Property(e => e.WarehouseId).IsRequired();
        _ = builder.Property(e => e.Number).HasMaxLength(CrossDockOrder.NumberMaxLength).IsRequired();
        _ = builder.Property(e => e.InboundReference).HasMaxLength(CrossDockOrder.ReferenceMaxLength).IsRequired();
        _ = builder.Property(e => e.OutboundReference).HasMaxLength(CrossDockOrder.ReferenceMaxLength).IsRequired();
        _ = builder.Property(e => e.InboundDoorId);
        _ = builder.Property(e => e.OutboundDoorId);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.PlannedInboundAt);
        _ = builder.Property(e => e.PlannedOutboundAt);
        _ = builder.Property(e => e.ReceivedAt);
        _ = builder.Property(e => e.ShippedAt);
        _ = builder.Property(e => e.Notes);
        _ = builder.Property(e => e.AdrHasDangerousGoods);
        _ = builder.Property(e => e.AdrTotalPoints).HasPrecision(12, 2);
        _ = builder.Property(e => e.AdrRequiresFullAdr);
        _ = builder.Property(e => e.AdrBlocked);
        _ = builder.Property(e => e.AdrAssessment);
        _ = builder.Property(e => e.AdrCheckedAt);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Warehouse>().WithMany().HasForeignKey(e => e.WarehouseId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<DockDoor>().WithMany().HasForeignKey(e => e.InboundDoorId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<DockDoor>().WithMany().HasForeignKey(e => e.OutboundDoorId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(e => new { e.TenantId, e.CompanyId, e.Number }).IsUnique().HasFilter("deleted_at IS NULL");

        // A null company never collides in a unique index, so the numbers of rows without company need their own index.
        _ = builder.HasIndex(e => new { e.TenantId, e.Number }).IsUnique().HasFilter("company_id IS NULL AND deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.WarehouseId, e.Status });
        _ = builder.HasIndex(e => e.CompanyId);
    }
}
