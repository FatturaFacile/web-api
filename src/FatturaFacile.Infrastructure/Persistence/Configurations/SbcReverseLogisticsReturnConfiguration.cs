// <copyright file="SbcReverseLogisticsReturnConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales.BoundedContext;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="SbcReverseLogisticsReturn"/> to "sbc_reverse_logistics_returns". The tenant cascades on delete.
/// </summary>
public sealed class SbcReverseLogisticsReturnConfiguration : IEntityTypeConfiguration<SbcReverseLogisticsReturn>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SbcReverseLogisticsReturn> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sbc_reverse_logistics_returns");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId).HasColumnName("tenant_id");
        _ = builder.Property(e => e.DossierId).HasColumnName("dossier_id");
        _ = builder.Property(e => e.OriginalInvoiceId).HasColumnName("original_invoice_id");
        _ = builder.Property(e => e.CreditNoteDocumentId).HasColumnName("credit_note_document_id");
        _ = builder.Property(e => e.RmaNumber).HasColumnName("rma_number").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.ReturnReason).HasColumnName("return_reason").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.IsAdvanceCrossShipping).HasColumnName("is_advance_cross_shipping");
        _ = builder.Property(e => e.ReplacementShipmentRef).HasColumnName("replacement_shipment_ref").HasMaxLength(255);
        _ = builder.Property(e => e.BStockGrade).HasColumnName("b_stock_grade").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.InventoryDisposition).HasColumnName("inventory_disposition").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.OriginalInvoiceDate).HasColumnName("original_invoice_date");
        _ = builder.Property(e => e.DaysSinceInvoice).HasColumnName("days_since_invoice");
        _ = builder.Property(e => e.Art26Dpr63372VatRecoverable).HasColumnName("art26_dpr633_72_vat_recoverable");
        _ = builder.Property(e => e.Art26ComplianceNote).HasColumnName("art26_compliance_note").HasMaxLength(255);
        _ = builder.Property(e => e.ReturnNetAmount).HasColumnName("return_net_amount").HasPrecision(18, 2);
        _ = builder.Property(e => e.ReturnVatAmount).HasColumnName("return_vat_amount").HasPrecision(18, 2);
        _ = builder.Property(e => e.CreditNoteGrossAmount).HasColumnName("credit_note_gross_amount").HasPrecision(18, 2);
        _ = builder.Property(e => e.Currency).HasColumnName("currency").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.Status).HasColumnName("status").HasMaxLength(255).IsRequired();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.TenantId);
    }
}
