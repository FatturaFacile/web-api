// <copyright file="PickingCartSlotConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Wms;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="PickingCartSlot"/> to "wms_picking_cart_slots".
/// </summary>
public sealed class PickingCartSlotConfiguration : IEntityTypeConfiguration<PickingCartSlot>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<PickingCartSlot> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("wms_picking_cart_slots");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.PickingCartId).IsRequired();
        _ = builder.Property(e => e.SlotNumber);
        _ = builder.Property(e => e.SlotCode).HasMaxLength(PickingCartSlot.CodeMaxLength).IsRequired();
        _ = builder.Property(e => e.Barcode).HasMaxLength(PickingCartSlot.BarcodeMaxLength).IsRequired();
        _ = builder.Property(e => e.CurrentWaveOrderId);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<PickingCart>().WithMany().HasForeignKey(e => e.PickingCartId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.PickingCartId, e.SlotNumber });
        _ = builder.HasIndex(e => e.CompanyId);
    }
}
