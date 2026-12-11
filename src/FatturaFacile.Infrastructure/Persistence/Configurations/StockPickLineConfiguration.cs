// <copyright file="StockPickLineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="StockPickLine"/> to "stock_pick_lines".
/// </summary>
public sealed class StockPickLineConfiguration : IEntityTypeConfiguration<StockPickLine>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<StockPickLine> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("stock_pick_lines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(l => l.TenantId);
        _ = builder.Property(l => l.StockPickListId).IsRequired();
        _ = builder.Property(l => l.StockItemId).IsRequired();
        _ = builder.Property(l => l.WarehouseBinId).IsRequired();
        _ = builder.Property(l => l.LotId);
        _ = builder.Property(l => l.QuantityToPick).HasPrecision(18, 4);
        _ = builder.Property(l => l.QuantityPicked).HasPrecision(18, 4);
        _ = builder.Property(l => l.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(l => l.SequenceNumber);
        _ = builder.Property(l => l.StockReservationId);
        _ = builder.Property(l => l.KitProductId);
        _ = builder.Property(l => l.PickedAt);
        _ = builder.Property(l => l.PickedByUserId);
        _ = builder.Property(l => l.DestinationBinId);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(l => l.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<StockPickList>().WithMany().HasForeignKey(l => l.StockPickListId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<StockItem>().WithMany().HasForeignKey(l => l.StockItemId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasOne<WarehouseBin>().WithMany().HasForeignKey(l => l.WarehouseBinId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasOne<StockLot>().WithMany().HasForeignKey(l => l.LotId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasOne<WarehouseBin>().WithMany().HasForeignKey(l => l.DestinationBinId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(l => new { l.StockPickListId, l.Status });
    }
}
