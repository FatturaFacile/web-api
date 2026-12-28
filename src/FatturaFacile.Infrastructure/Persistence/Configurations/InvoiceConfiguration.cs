// <copyright file="InvoiceConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="Invoice"/> to "invoices". The sources of an invoice (quote, order, delivery note, proforma, credited
/// invoice, payment term, free trade agreement) are cleared when they are deleted, like the Laravel foreign keys.
/// </summary>
public sealed class InvoiceConfiguration : IEntityTypeConfiguration<Invoice>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<Invoice> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("invoices");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        MapIdentity(builder);
        MapAmounts(builder);
        MapTerms(builder);
        MapReadOnlyColumns(builder);

        _ = builder.Ignore(i => i.IsCreditNote);
        _ = builder.Ignore(i => i.IsProforma);
        _ = builder.Ignore(i => i.AmountDue);
        _ = builder.Ignore(i => i.OutstandingAmount);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(i => i.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Contact>().WithMany().HasForeignKey(i => i.ContactId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<PaymentTerm>().WithMany().HasForeignKey(i => i.PaymentTermId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<Quote>().WithMany().HasForeignKey(i => i.QuoteId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<SalesOrder>().WithMany().HasForeignKey(i => i.SalesOrderId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<DeliveryNote>().WithMany().HasForeignKey(i => i.DeliveryNoteId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<Invoice>().WithMany().HasForeignKey(i => i.ProformaId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<Invoice>().WithMany().HasForeignKey(i => i.RelatedInvoiceId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<FreeTradeAgreement>().WithMany().HasForeignKey(i => i.FreeTradeAgreementId).OnDelete(DeleteBehavior.SetNull);

        _ = builder.Property(i => i.BranchId);
        _ = builder.Property(i => i.TransportSurchargeAmount).HasPrecision(15, 2);
        _ = builder.HasIndex(i => i.BranchId);
        _ = builder.HasIndex(i => i.InvoiceNumber);
        _ = builder.HasIndex(i => i.Jurisdiction);
        _ = builder.HasIndex(i => i.PaymentStatus);
        _ = builder.HasIndex(i => i.Status);
        _ = builder.HasIndex(i => i.QuoteId);
        _ = builder.HasIndex(i => i.SalesOrderId);
        _ = builder.HasIndex(i => i.DeliveryNoteId);
        _ = builder.HasIndex(i => i.ProformaId);
        _ = builder.HasIndex(i => i.RelatedInvoiceId);
        _ = builder.HasIndex(i => i.ProjectId);
        _ = builder.HasIndex(i => new { i.TenantId, i.DueDate });
        _ = builder.HasIndex(i => new { i.TenantId, i.Date });
    }

    private static void MapIdentity(EntityTypeBuilder<Invoice> builder)
    {
        _ = builder.Property(i => i.TenantId);
        _ = builder.Property(i => i.ContactId).IsRequired();
        _ = builder.Property(i => i.InvoiceType).HasMaxLength(Invoice.ShortTextMaxLength).IsRequired();
        _ = builder.Property(i => i.InvoiceNumber).HasMaxLength(Invoice.ShortTextMaxLength).IsRequired();
        _ = builder.Property(i => i.FiscalYear);
        _ = builder.Property(i => i.SequentialNumber);
        _ = builder.Property(i => i.Date);
        _ = builder.Property(i => i.DueDate);
        _ = builder.Property(i => i.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(i => i.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(i => i.PaymentStatus).HasMaxLength(30).IsRequired();
        _ = builder.Property(i => i.Jurisdiction).HasMaxLength(2).IsRequired();
        _ = builder.Property(i => i.SplitPayment);
        _ = builder.Property(i => i.ReverseCharge);
        _ = builder.Property(i => i.IsDeposit);
        _ = builder.Property(i => i.PostedAt);
        _ = builder.Property(i => i.PostedBy);
    }

    private static void MapAmounts(EntityTypeBuilder<Invoice> builder)
    {
        _ = builder.Property(i => i.ExchangeRate).HasPrecision(18, 6);
        _ = builder.Property(i => i.ExchangeRateSource).HasMaxLength(Invoice.ShortTextMaxLength);
        _ = builder.Property(i => i.ExchangeRateDate);
        _ = builder.Property(i => i.DeclarationOfIntentId);
        _ = builder.Property(i => i.BankName).HasMaxLength(Invoice.ShortTextMaxLength);
        _ = builder.Property(i => i.BankIban).HasMaxLength(Invoice.BankIbanMaxLength);
        _ = builder.Property(i => i.Subtotal).HasPrecision(18, 2);
        _ = builder.Property(i => i.DiscountAmount).HasPrecision(18, 2);
        _ = builder.Property(i => i.TotalNet).HasPrecision(18, 2);
        _ = builder.Property(i => i.TotalTax).HasPrecision(18, 2);
        _ = builder.Property(i => i.TotalGross).HasPrecision(18, 2);
        _ = builder.Property(i => i.RoundingAmount).HasPrecision(18, 2);
        _ = builder.Property(i => i.ReceivableAmount).HasPrecision(18, 2);
        _ = builder.Property(i => i.TotalPaid).HasPrecision(18, 2);
        _ = builder.Property(i => i.FreightAmount).HasPrecision(18, 2);
        _ = builder.Property(i => i.InsuranceAmount).HasPrecision(18, 2);
        _ = builder.Property(i => i.StampDutyApplied);
        _ = builder.Property(i => i.StampDutyAmount).HasPrecision(18, 2);
        _ = builder.Property(i => i.StampDutyCharged);
        _ = builder.Property(i => i.EnasarcoEnabled);
        _ = builder.Property(i => i.EnasarcoAgentType).HasMaxLength(Invoice.ShortTextMaxLength);
        _ = builder.Property(i => i.EnasarcoPercent).HasPrecision(5, 2);
        _ = builder.Property(i => i.EnasarcoCommissions).HasPrecision(18, 2);
        _ = builder.Property(i => i.EnasarcoBase).HasPrecision(18, 2);
        _ = builder.Property(i => i.EnasarcoAmount).HasPrecision(18, 2);
    }

    private static void MapTerms(EntityTypeBuilder<Invoice> builder)
    {
        _ = builder.Property(i => i.PaymentTermId);
        _ = builder.Property(i => i.PaymentMethod).HasMaxLength(Invoice.ShortTextMaxLength);
        _ = builder.Property(i => i.PaymentTerms).HasMaxLength(Invoice.ShortTextMaxLength);
        _ = builder.Property(i => i.Notes);
        _ = builder.Property(i => i.Locale).HasMaxLength(10);
        _ = builder.Property(i => i.ProformaId);
        _ = builder.Property(i => i.SalesOrderId);
        _ = builder.Property(i => i.DeliveryNoteId);
        _ = builder.Property(i => i.QuoteId);
        _ = builder.Property(i => i.RelatedInvoiceId);
        _ = builder.Property(i => i.ProjectId);
        _ = builder.Property(i => i.ProjectMilestoneId);
        _ = builder.Property(i => i.FreeTradeAgreementId);
        _ = builder.Property(i => i.OriginDeclarationText);
        _ = builder.Property(i => i.DutyExemptionEligible);
        _ = builder.Property(i => i.Incoterm).HasMaxLength(3);
        _ = builder.Property(i => i.IncotermPlace).HasMaxLength(Invoice.IncotermPlaceMaxLength);
    }

    private static void MapReadOnlyColumns(EntityTypeBuilder<Invoice> builder)
    {
        _ = builder.Property(i => i.SalesRepId);
        _ = builder.Property(i => i.EbillStatus).HasMaxLength(Invoice.ShortTextMaxLength);
        _ = builder.Property(i => i.EbillTransmissionId).HasMaxLength(Invoice.ShortTextMaxLength);
        _ = builder.Property(i => i.EbillLastEventAt);
        _ = builder.Property(i => i.PaCig).HasMaxLength(Invoice.ShortTextMaxLength);
        _ = builder.Property(i => i.PaCup).HasMaxLength(Invoice.ShortTextMaxLength);
        _ = builder.Property(i => i.PaCigExemptionReason).HasMaxLength(Invoice.ShortTextMaxLength);
        _ = builder.Property(i => i.PaSplitPaymentExemption).HasMaxLength(Invoice.ShortTextMaxLength);
        _ = builder.Property(i => i.PaReferenceBlock).HasMaxLength(Invoice.ShortTextMaxLength);
        _ = builder.Property(i => i.PaReferenceId).HasMaxLength(Invoice.ShortTextMaxLength);
        _ = builder.Property(i => i.PaReferenceDate);
        _ = builder.Property(i => i.NsoOrderId).HasMaxLength(Invoice.ShortTextMaxLength);
        _ = builder.Property(i => i.DocumentType).HasMaxLength(10);
        _ = builder.Property(i => i.SourcePassiveInvoiceId);
        _ = builder.Property(i => i.VatNature).HasMaxLength(10);
        _ = builder.Property(i => i.QrReference).HasMaxLength(Invoice.QrReferenceMaxLength);
        _ = builder.HasIndex(i => i.QrReference);
        _ = builder.Ignore(i => i.IsSelfInvoice);
        _ = builder.HasIndex(i => new { i.SourcePassiveInvoiceId, i.DocumentType });
    }
}
