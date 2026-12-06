// <copyright file="InvoiceItemConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="InvoiceItem"/> to "invoice_items". The product has no foreign key (the products table is not part of
/// this API yet); the order, delivery note and down-payment lines are plain references.
/// </summary>
public sealed class InvoiceItemConfiguration : IEntityTypeConfiguration<InvoiceItem>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<InvoiceItem> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("invoice_items");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(i => i.TenantId);
        _ = builder.Property(i => i.InvoiceId).IsRequired();
        _ = builder.Property(i => i.Position);
        _ = builder.Property(i => i.ProductId);
        _ = builder.Property(i => i.Description).HasMaxLength(InvoiceItem.DescriptionMaxLength).IsRequired();
        _ = builder.Property(i => i.Quantity).HasPrecision(18, 4);
        _ = builder.Property(i => i.UnitPrice).HasPrecision(18, 4);
        _ = builder.Property(i => i.TaxRate).HasPrecision(7, 2);
        _ = builder.Property(i => i.DiscountPercentage).HasPrecision(7, 2);
        _ = builder.Property(i => i.LineTotal).HasPrecision(18, 2);
        _ = builder.Property(i => i.SalesOrderItemId);
        _ = builder.Property(i => i.DeliveryNoteItemId);
        _ = builder.Property(i => i.DeductedInvoiceItemId);
        _ = builder.Property(i => i.Uom).HasMaxLength(InvoiceItem.UomMaxLength).IsRequired();
        _ = builder.Property(i => i.TaricCode).HasMaxLength(10);
        _ = builder.Property(i => i.CountryOfOrigin).HasMaxLength(2);
        _ = builder.Property(i => i.OriginType).HasMaxLength(30);
        _ = builder.Property(i => i.MadeInLabel).HasMaxLength(InvoiceItem.MadeInLabelMaxLength);
        _ = builder.Property(i => i.CompetenceStartDate);
        _ = builder.Property(i => i.CompetenceEndDate);
        _ = builder.Property(i => i.PaCig).HasMaxLength(InvoiceItem.MadeInLabelMaxLength);
        _ = builder.Property(i => i.PaCup).HasMaxLength(InvoiceItem.MadeInLabelMaxLength);
        _ = builder.Property(i => i.NsoOrderLineId).HasMaxLength(InvoiceItem.MadeInLabelMaxLength);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(i => i.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Invoice>().WithMany().HasForeignKey(i => i.InvoiceId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(i => i.InvoiceId);
        _ = builder.HasIndex(i => i.ProductId);
        _ = builder.HasIndex(i => i.SalesOrderItemId);
        _ = builder.HasIndex(i => i.DeliveryNoteItemId);
        _ = builder.HasIndex(i => i.DeductedInvoiceItemId);
    }
}
