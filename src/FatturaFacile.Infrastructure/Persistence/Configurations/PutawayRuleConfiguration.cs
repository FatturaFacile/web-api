// <copyright file="PutawayRuleConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="PutawayRule"/> to "putaway_rules".
/// </summary>
public sealed class PutawayRuleConfiguration : IEntityTypeConfiguration<PutawayRule>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PutawayRule> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("putaway_rules");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(r => r.TenantId);
        _ = builder.Property(r => r.WarehouseId).IsRequired();
        _ = builder.Property(r => r.StockItemId);
        _ = builder.Property(r => r.CategoryId);
        _ = builder.Property(r => r.TargetZoneId);
        _ = builder.Property(r => r.TargetBinId);
        _ = builder.Property(r => r.BinType).HasMaxLength(30);
        _ = builder.Property(r => r.AbcClass).HasMaxLength(1);
        _ = builder.Property(r => r.TemperatureControl).HasMaxLength(30);
        _ = builder.Property(r => r.PackagingUnit).HasMaxLength(30);
        _ = builder.Property(r => r.Strategy).HasMaxLength(30).IsRequired();
        _ = builder.Property(r => r.Priority);
        _ = builder.Property(r => r.IsActive);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(r => r.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Warehouse>().WithMany().HasForeignKey(r => r.WarehouseId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<StockItem>().WithMany().HasForeignKey(r => r.StockItemId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<StockItemCategory>().WithMany().HasForeignKey(r => r.CategoryId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<WarehouseZone>().WithMany().HasForeignKey(r => r.TargetZoneId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<WarehouseBin>().WithMany().HasForeignKey(r => r.TargetBinId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(r => new { r.WarehouseId, r.IsActive, r.Priority });
    }
}
