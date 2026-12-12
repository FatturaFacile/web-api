// <copyright file="ItemLogisticsProfileConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Wms;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="ItemLogisticsProfile"/> to "wms_item_logistics_profiles".
/// </summary>
public sealed class ItemLogisticsProfileConfiguration : IEntityTypeConfiguration<ItemLogisticsProfile>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<ItemLogisticsProfile> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("wms_item_logistics_profiles");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.StockItemId).IsRequired();
        _ = builder.Property(e => e.LengthCm).HasPrecision(8, 2);
        _ = builder.Property(e => e.WidthCm).HasPrecision(8, 2);
        _ = builder.Property(e => e.HeightCm).HasPrecision(8, 2);
        _ = builder.Property(e => e.IsStackable);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<StockItem>().WithMany().HasForeignKey(e => e.StockItemId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.StockItemId });
        _ = builder.HasIndex(e => e.CompanyId);
    }
}
