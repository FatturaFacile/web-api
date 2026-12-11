// <copyright file="StockReservationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="StockReservation"/> to "stock_reservations".
/// </summary>
public sealed class StockReservationConfiguration : IEntityTypeConfiguration<StockReservation>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<StockReservation> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("stock_reservations");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(r => r.TenantId);
        _ = builder.Property(r => r.CompanyId);
        _ = builder.Property(r => r.StockItemId).IsRequired();
        _ = builder.Property(r => r.WarehouseId).IsRequired();
        _ = builder.Property(r => r.LotId);
        _ = builder.Property(r => r.Quantity).HasPrecision(18, 4);
        _ = builder.Property(r => r.ReservedForType).HasMaxLength(StockReservation.ReservedForTypeMaxLength);
        _ = builder.Property(r => r.ReservedForId);
        _ = builder.Property(r => r.ReservedByUserId);
        _ = builder.Property(r => r.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(r => r.ExpiresAt);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(r => r.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<StockItem>().WithMany().HasForeignKey(r => r.StockItemId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasOne<Warehouse>().WithMany().HasForeignKey(r => r.WarehouseId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasOne<StockLot>().WithMany().HasForeignKey(r => r.LotId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(r => new { r.ReservedForType, r.ReservedForId });
    }
}
