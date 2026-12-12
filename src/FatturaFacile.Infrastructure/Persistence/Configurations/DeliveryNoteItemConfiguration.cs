// <copyright file="DeliveryNoteItemConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="DeliveryNoteItem"/> to "delivery_note_items". The product has no foreign key (the products table is
/// not part of this API yet); a deleted order line clears the link of the note line.
/// </summary>
public sealed class DeliveryNoteItemConfiguration : IEntityTypeConfiguration<DeliveryNoteItem>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<DeliveryNoteItem> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("delivery_note_items");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(i => i.TenantId);
        _ = builder.Property(i => i.DeliveryNoteId).IsRequired();
        _ = builder.Property(i => i.Position);
        _ = builder.Property(i => i.SalesOrderItemId);
        _ = builder.Property(i => i.ProductId);
        _ = builder.Property(i => i.Description).HasMaxLength(DeliveryNoteItem.DescriptionMaxLength).IsRequired();
        _ = builder.Property(i => i.Quantity).HasPrecision(18, 4);
        _ = builder.Property(i => i.UnitPrice).HasPrecision(18, 4);
        _ = builder.Property(i => i.TaxRate).HasPrecision(7, 2);
        _ = builder.Property(i => i.Uom).HasMaxLength(DeliveryNoteItem.UomMaxLength);
        _ = builder.Property(i => i.InvoicedQuantity).HasPrecision(18, 4);
        _ = builder.Property(i => i.WeighbridgeTicketId);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(i => i.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<DeliveryNote>().WithMany().HasForeignKey(i => i.DeliveryNoteId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<SalesOrderItem>().WithMany().HasForeignKey(i => i.SalesOrderItemId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(i => i.DeliveryNoteId);
        _ = builder.HasIndex(i => i.SalesOrderItemId);
    }
}
