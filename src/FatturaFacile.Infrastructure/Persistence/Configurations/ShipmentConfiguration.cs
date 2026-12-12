// <copyright file="ShipmentConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="Shipment"/> to "shipments".
/// </summary>
public sealed class ShipmentConfiguration : IEntityTypeConfiguration<Shipment>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<Shipment> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("shipments");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(s => s.TenantId);
        _ = builder.Property(s => s.ShippingCarrierId);
        _ = builder.Property(s => s.StockPackingListId);
        _ = builder.Property(s => s.DeliveryNoteId);
        _ = builder.Property(s => s.ShipmentNumber).HasMaxLength(Shipment.NumberMaxLength).IsRequired();
        _ = builder.Property(s => s.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(s => s.TrackingNumber).HasMaxLength(100);
        _ = builder.Property(s => s.CarrierReference).HasMaxLength(100);
        _ = builder.Property(s => s.RecipientJson).HasColumnName("recipient").IsRequired();
        _ = builder.Property(s => s.PackagesCount);
        _ = builder.Property(s => s.GrossWeightKg).HasPrecision(12, 3);
        _ = builder.Property(s => s.LabelFormat).HasMaxLength(10);
        _ = builder.Property(s => s.LabelContent);
        _ = builder.Property(s => s.DeliveredAt);
        _ = builder.Ignore(s => s.IsFinal);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(s => s.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<ShippingCarrier>().WithMany().HasForeignKey(s => s.ShippingCarrierId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasOne<DeliveryNote>().WithMany().HasForeignKey(s => s.DeliveryNoteId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(s => s.Status);
        _ = builder.HasIndex(s => s.TenantId);
    }
}
