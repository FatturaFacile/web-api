// <copyright file="CrossDockLineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Wms;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="CrossDockLine"/> to "wms_cross_dock_lines".
/// </summary>
public sealed class CrossDockLineConfiguration : IEntityTypeConfiguration<CrossDockLine>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CrossDockLine> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("wms_cross_dock_lines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.CrossDockOrderId).IsRequired();
        _ = builder.Property(e => e.StockItemId).IsRequired();
        _ = builder.Property(e => e.InboundQuantity).HasPrecision(18, 4);
        _ = builder.Property(e => e.ReceivedQuantity).HasPrecision(18, 4);
        _ = builder.Property(e => e.OutboundQuantity).HasPrecision(18, 4);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<CrossDockOrder>().WithMany().HasForeignKey(e => e.CrossDockOrderId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<StockItem>().WithMany().HasForeignKey(e => e.StockItemId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.CrossDockOrderId });
        _ = builder.HasIndex(e => e.CompanyId);
    }
}
