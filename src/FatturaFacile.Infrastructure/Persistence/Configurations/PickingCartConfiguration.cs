// <copyright file="PickingCartConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Wms;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="PickingCart"/> to "wms_picking_carts".
/// </summary>
public sealed class PickingCartConfiguration : IEntityTypeConfiguration<PickingCart>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<PickingCart> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("wms_picking_carts");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.WarehouseId).IsRequired();
        _ = builder.Property(e => e.Code).HasMaxLength(PickingCart.CodeMaxLength).IsRequired();
        _ = builder.Property(e => e.Barcode).HasMaxLength(PickingCart.BarcodeMaxLength).IsRequired();
        _ = builder.Property(e => e.SlotCount);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Notes);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Warehouse>().WithMany().HasForeignKey(e => e.WarehouseId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.Code });
        _ = builder.HasIndex(e => new { e.TenantId, e.Barcode });
        _ = builder.HasIndex(e => new { e.TenantId, e.WarehouseId, e.Status });
        _ = builder.HasIndex(e => e.CompanyId);
    }
}
