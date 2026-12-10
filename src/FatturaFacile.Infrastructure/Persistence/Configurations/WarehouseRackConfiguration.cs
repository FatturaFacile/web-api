// <copyright file="WarehouseRackConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="WarehouseRack"/> to "warehouse_racks".
/// </summary>
public sealed class WarehouseRackConfiguration : IEntityTypeConfiguration<WarehouseRack>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<WarehouseRack> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("warehouse_racks");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(r => r.TenantId);
        _ = builder.Property(r => r.WarehouseAisleId).IsRequired();
        _ = builder.Property(r => r.Code).HasMaxLength(WarehouseRack.CodeMaxLength).IsRequired();

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(r => r.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<WarehouseAisle>().WithMany().HasForeignKey(r => r.WarehouseAisleId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(r => new { r.WarehouseAisleId, r.Code });
    }
}
