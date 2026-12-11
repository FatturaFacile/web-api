// <copyright file="StockLotLinkConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="StockLotLink"/> to "stock_lot_links".
/// </summary>
public sealed class StockLotLinkConfiguration : IEntityTypeConfiguration<StockLotLink>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<StockLotLink> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("stock_lot_links");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(l => l.TenantId);
        _ = builder.Property(l => l.LotId).IsRequired();
        _ = builder.Property(l => l.ComponentLotId).IsRequired();
        _ = builder.Property(l => l.QuantityConsumed).HasPrecision(18, 4);
        _ = builder.Property(l => l.ProductionOrderId);
        _ = builder.Property(l => l.Notes).HasMaxLength(StockLotLink.NotesMaxLength);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(l => l.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<StockLot>().WithMany().HasForeignKey(l => l.LotId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<StockLot>().WithMany().HasForeignKey(l => l.ComponentLotId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(l => new { l.TenantId, l.LotId });
        _ = builder.HasIndex(l => l.ComponentLotId);
    }
}
