// <copyright file="StockPackingListConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="StockPackingList"/> to "stock_packing_lists".
/// </summary>
public sealed class StockPackingListConfiguration : IEntityTypeConfiguration<StockPackingList>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<StockPackingList> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("stock_packing_lists");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.StockPickListId).IsRequired();
        _ = builder.Property(e => e.PackingNumber).HasMaxLength(StockPackingList.NumberMaxLength).IsRequired();
        _ = builder.Property(e => e.PackedByUserId);
        _ = builder.Property(e => e.PackedAt);
        _ = builder.Property(e => e.DeliveryNoteId);
        _ = builder.Property(e => e.TotalPackages);
        _ = builder.Property(e => e.TotalWeightKg).HasPrecision(18, 3);
        _ = builder.Property(e => e.NetWeightKg).HasPrecision(18, 3);
        _ = builder.Property(e => e.TotalVolumeM3).HasPrecision(18, 5);
        _ = builder.Property(e => e.CartonsCount);
        _ = builder.Property(e => e.PalletsCount);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<StockPickList>().WithMany().HasForeignKey(e => e.StockPickListId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<DeliveryNote>().WithMany().HasForeignKey(e => e.DeliveryNoteId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(e => e.StockPickListId);
        _ = builder.HasIndex(e => new { e.TenantId, e.PackingNumber });
    }
}
