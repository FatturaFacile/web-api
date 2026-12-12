// <copyright file="LoadUnitItemConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Wms;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="LoadUnitItem"/> to the Laravel table "wms_load_unit_items".
/// </summary>
public sealed class LoadUnitItemConfiguration : IEntityTypeConfiguration<LoadUnitItem>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<LoadUnitItem> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("wms_load_unit_items");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.LoadUnitId).IsRequired();
        _ = builder.Property(e => e.StockItemId).IsRequired();
        _ = builder.Property(e => e.LotId);
        _ = builder.Property(e => e.Quantity).HasPrecision(18, 4);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<LoadUnit>().WithMany().HasForeignKey(e => e.LoadUnitId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<StockItem>().WithMany().HasForeignKey(e => e.StockItemId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<StockLot>().WithMany().HasForeignKey(e => e.LotId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(e => new { e.TenantId, e.LoadUnitId });
        _ = builder.HasIndex(e => new { e.TenantId, e.StockItemId });
        _ = builder.HasIndex(e => e.CompanyId);
    }
}
