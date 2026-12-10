// <copyright file="WarehouseAisleConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="WarehouseAisle"/> to "warehouse_aisles".
/// </summary>
public sealed class WarehouseAisleConfiguration : IEntityTypeConfiguration<WarehouseAisle>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<WarehouseAisle> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("warehouse_aisles");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(a => a.TenantId);
        _ = builder.Property(a => a.WarehouseZoneId).IsRequired();
        _ = builder.Property(a => a.Code).HasMaxLength(WarehouseAisle.CodeMaxLength).IsRequired();

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(a => a.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<WarehouseZone>().WithMany().HasForeignKey(a => a.WarehouseZoneId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(a => new { a.WarehouseZoneId, a.Code });
    }
}
