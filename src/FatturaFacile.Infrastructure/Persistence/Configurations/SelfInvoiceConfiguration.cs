// <copyright file="SelfInvoiceConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Esterometro;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Sdi;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="SelfInvoice"/> to the self_invoices table.</summary>
public sealed class SelfInvoiceConfiguration : IEntityTypeConfiguration<SelfInvoice>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SelfInvoice> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("self_invoices");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.PassiveInvoiceId);
        _ = builder.Property(e => e.LinkedFpaDocumentId);
        _ = builder.Property(e => e.SupplierId);
        _ = builder.Property(e => e.DocumentType).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.SuggestedDocumentType).HasMaxLength(10);
        _ = builder.Property(e => e.IsTypeOverridden);
        _ = builder.Property(e => e.OverrideReason).HasMaxLength(500);
        _ = builder.Property(e => e.ComplianceWarnings);
        _ = builder.Property(e => e.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.SdiStatus).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.DocumentNumber).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.FiscalYear);
        _ = builder.Property(e => e.SequentialNumber);
        _ = builder.Property(e => e.SectionalCode).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.IntegrationDate);
        _ = builder.Property(e => e.OperationDate);
        _ = builder.Property(e => e.ReceiptDate);
        _ = builder.Property(e => e.TransmissionDeadlineDate);
        _ = builder.Property(e => e.RegularizationTrigger).HasMaxLength(30);
        _ = builder.Property(e => e.SupplierCountryCode).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.SupplierRegion).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.SupplierName).HasMaxLength(200).IsRequired();
        _ = builder.Property(e => e.SupplierVatNumber).HasMaxLength(40);
        _ = builder.Property(e => e.SupplierFiscalCode).HasMaxLength(30);
        _ = builder.Property(e => e.SupplierAddress);
        _ = builder.Property(e => e.OriginalInvoiceNumber).HasMaxLength(80);
        _ = builder.Property(e => e.OriginalInvoiceDate);
        _ = builder.Property(e => e.OriginalSdiIdentifier).HasMaxLength(64);
        _ = builder.Property(e => e.OriginalCurrency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.OriginalNetAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.OriginalVatAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.OriginalGrossAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.ExchangeRate).HasPrecision(18, 6);
        _ = builder.Property(e => e.ExchangeRateDate);
        _ = builder.Property(e => e.ExchangeRateSource).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.TaxableAmountEur).HasPrecision(18, 2);
        _ = builder.Property(e => e.VatAmountEur).HasPrecision(18, 2);
        _ = builder.Property(e => e.DeductibleVatEur).HasPrecision(18, 2);
        _ = builder.Property(e => e.NonDeductibleVatEur).HasPrecision(18, 2);
        _ = builder.Property(e => e.GrossAmountEur).HasPrecision(18, 2);
        _ = builder.Property(e => e.SoggettoEmittente).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.RecipientCode).HasMaxLength(7).IsRequired();
        _ = builder.Property(e => e.SdiIdentificativo).HasMaxLength(100);
        _ = builder.Property(e => e.SdiFilename).HasMaxLength(150);
        _ = builder.Property(e => e.SdiProgressive).HasMaxLength(10);
        _ = builder.Property(e => e.XmlContent);
        _ = builder.Property(e => e.XmlSha256).HasMaxLength(64);
        _ = builder.Property(e => e.SignedStoragePath).HasMaxLength(255);
        _ = builder.Property(e => e.SentAt);
        _ = builder.Property(e => e.DeliveredAt);
        _ = builder.Property(e => e.RejectedAt);
        _ = builder.Property(e => e.RejectionCode).HasMaxLength(50);
        _ = builder.Property(e => e.RejectionDescription);
        _ = builder.Property(e => e.SalesVatEntryId);
        _ = builder.Property(e => e.PurchaseVatEntryId);
        _ = builder.Property(e => e.JournalEntryId);
        _ = builder.Property(e => e.IsVatReconciled);
        _ = builder.Property(e => e.Notes);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<PassiveInvoice>().WithMany().HasForeignKey(e => e.PassiveInvoiceId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<FpaDocument>().WithMany().HasForeignKey(e => e.LinkedFpaDocumentId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<Contact>().WithMany().HasForeignKey(e => e.SupplierId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(e => new { e.TenantId, e.Status }).HasDatabaseName("si_tenant_status_idx");
        _ = builder.HasIndex(e => new { e.TenantId, e.FiscalYear, e.SequentialNumber }).IsUnique().HasFilter("deleted_at IS NULL").HasDatabaseName("si_tenant_year_seq_uq");
    }
}
