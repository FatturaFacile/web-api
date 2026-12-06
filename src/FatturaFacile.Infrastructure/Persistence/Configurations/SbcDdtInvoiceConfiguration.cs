// <copyright file="SbcDdtInvoiceConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales.BoundedContext;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="SbcDdtInvoice"/> to "sbc_ddt_invoices". The tenant cascades on delete.
/// </summary>
public sealed class SbcDdtInvoiceConfiguration : IEntityTypeConfiguration<SbcDdtInvoice>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SbcDdtInvoice> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sbc_ddt_invoices");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId).HasColumnName("tenant_id");
        _ = builder.Property(e => e.DossierId).HasColumnName("dossier_id");
        _ = builder.Property(e => e.SalesOrderId).HasColumnName("sales_order_id");
        _ = builder.Property(e => e.RelatedDocumentId).HasColumnName("related_document_id");
        _ = builder.Property(e => e.DocumentKind).HasColumnName("document_kind").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.DocumentNumber).HasColumnName("document_number").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.SdiDocType).HasColumnName("sdi_doc_type").HasMaxLength(255);
        _ = builder.Property(e => e.QrBillReference).HasColumnName("qr_bill_reference").HasMaxLength(255);
        _ = builder.Property(e => e.GroupedDdtNumbers).HasColumnName("grouped_ddt_numbers");
        _ = builder.Property(e => e.IsDropShipping).HasColumnName("is_drop_shipping");
        _ = builder.Property(e => e.DropShipSupplierName).HasColumnName("drop_ship_supplier_name").HasMaxLength(255);
        _ = builder.Property(e => e.Currency).HasColumnName("currency").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.TotalNet).HasColumnName("total_net").HasPrecision(18, 2);
        _ = builder.Property(e => e.TotalTax).HasColumnName("total_tax").HasPrecision(18, 2);
        _ = builder.Property(e => e.TotalGross).HasColumnName("total_gross").HasPrecision(18, 2);
        _ = builder.Property(e => e.IssueDate).HasColumnName("issue_date");
        _ = builder.Property(e => e.Status).HasColumnName("status").HasMaxLength(255).IsRequired();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.TenantId);
    }
}
