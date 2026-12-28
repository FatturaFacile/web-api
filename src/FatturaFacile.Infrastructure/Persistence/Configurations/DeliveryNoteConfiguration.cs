// <copyright file="DeliveryNoteConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="DeliveryNote"/> to "delivery_notes". The warehouse has no foreign key (the warehouses are not part
/// of this API yet). A sales order that is deleted leaves the note standing (the link is cleared).
/// </summary>
public sealed class DeliveryNoteConfiguration : IEntityTypeConfiguration<DeliveryNote>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<DeliveryNote> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("delivery_notes");
        _ = builder.Property(n => n.Locale).HasMaxLength(10);
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(n => n.TenantId);
        _ = builder.Property(n => n.ContactId).IsRequired();
        _ = builder.Property(n => n.SalesOrderId);
        _ = builder.Property(n => n.DdtNumber).HasMaxLength(DeliveryNote.ShortTextMaxLength).IsRequired();
        _ = builder.Property(n => n.Date);
        _ = builder.Property(n => n.TransportReason).HasMaxLength(DeliveryNote.ShortTextMaxLength).IsRequired();
        _ = builder.Property(n => n.GoodsAppearance).HasMaxLength(DeliveryNote.ShortTextMaxLength).IsRequired();
        _ = builder.Property(n => n.PackagesCount);
        _ = builder.Property(n => n.GrossWeightKg).HasPrecision(12, 2);
        _ = builder.Property(n => n.NetWeightKg).HasPrecision(12, 3);
        _ = builder.Property(n => n.CarrierName).HasMaxLength(DeliveryNote.ShortTextMaxLength);
        _ = builder.Property(n => n.CarrierLicensePlate).HasMaxLength(DeliveryNote.ShortTextMaxLength);
        _ = builder.Property(n => n.DepartureTime);
        _ = builder.Property(n => n.Notes);
        _ = builder.Property(n => n.ShippingAddress);
        _ = builder.Property(n => n.Courier).HasMaxLength(DeliveryNote.ShortTextMaxLength);
        _ = builder.Property(n => n.TrackingNumber).HasMaxLength(DeliveryNote.ShortTextMaxLength);
        _ = builder.Property(n => n.ShippingTerms).HasMaxLength(DeliveryNote.ShortTextMaxLength);
        _ = builder.Property(n => n.TransportBy).HasMaxLength(30);
        _ = builder.Property(n => n.WarehouseId);
        _ = builder.Property(n => n.ShowPrices);
        _ = builder.Property(n => n.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(n => n.ShippingStatus).HasMaxLength(30).IsRequired();
        _ = builder.Property(n => n.ShippedAt);
        _ = builder.Property(n => n.DeliveredAt);
        _ = builder.Property(n => n.Type).HasMaxLength(30).IsRequired();
        _ = builder.Ignore(n => n.IsIssued);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(n => n.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Contact>().WithMany().HasForeignKey(n => n.ContactId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<SalesOrder>().WithMany().HasForeignKey(n => n.SalesOrderId).OnDelete(DeleteBehavior.SetNull);

        _ = builder.HasIndex(n => n.Status);
        _ = builder.HasIndex(n => n.Type);
        _ = builder.HasIndex(n => n.SalesOrderId);
        _ = builder.HasIndex(n => n.DdtNumber);
        _ = builder.HasIndex(n => new { n.TenantId, n.Date });
        _ = builder.HasIndex(n => new { n.TenantId, n.Status });
    }
}
