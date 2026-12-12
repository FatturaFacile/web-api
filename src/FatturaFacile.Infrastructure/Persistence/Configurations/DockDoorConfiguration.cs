// <copyright file="DockDoorConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Wms;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="DockDoor"/> to the Laravel table "wms_dock_doors".
/// </summary>
public sealed class DockDoorConfiguration : IEntityTypeConfiguration<DockDoor>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<DockDoor> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("wms_dock_doors");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.WarehouseId).IsRequired();
        _ = builder.Property(e => e.Code).HasMaxLength(DockDoor.CodeMaxLength).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(DockDoor.NameMaxLength);
        _ = builder.Property(e => e.Direction).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.IsActive);
        _ = builder.Property(e => e.Notes);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Warehouse>().WithMany().HasForeignKey(e => e.WarehouseId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.WarehouseId, e.Code });
        _ = builder.HasIndex(e => e.CompanyId);
    }
}
