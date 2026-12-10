// <copyright file="WarehouseZoneConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="WarehouseZone"/> to "warehouse_zones".
/// </summary>
public sealed class WarehouseZoneConfiguration : IEntityTypeConfiguration<WarehouseZone>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<WarehouseZone> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("warehouse_zones");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(z => z.TenantId);
        _ = builder.Property(z => z.WarehouseId).IsRequired();
        _ = builder.Property(z => z.Code).HasMaxLength(WarehouseZone.CodeMaxLength).IsRequired();
        _ = builder.Property(z => z.Name).HasMaxLength(WarehouseZone.NameMaxLength).IsRequired();
        _ = builder.Property(z => z.ZoneType).HasMaxLength(50).IsRequired();

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(z => z.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Warehouse>().WithMany().HasForeignKey(z => z.WarehouseId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(z => new { z.WarehouseId, z.Code });
    }
}
