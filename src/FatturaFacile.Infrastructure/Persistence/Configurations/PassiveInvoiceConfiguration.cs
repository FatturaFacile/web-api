// <copyright file="PassiveInvoiceConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Purchases;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="PassiveInvoice"/> to "passive_invoices". The ledger entry, the declaration of intent, the cost center, the
/// approval workflow, the purchase order and the cost account have no foreign key: those tables are owned by other slices.
/// </summary>
public sealed class PassiveInvoiceConfiguration : IEntityTypeConfiguration<PassiveInvoice>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PassiveInvoice> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("passive_invoices");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(i => i.TenantId);
        _ = builder.Property(i => i.SupplierId).IsRequired();
        _ = builder.Property(i => i.InvoiceNumber).HasMaxLength(PassiveInvoice.ShortTextMaxLength).IsRequired();
        _ = builder.Property(i => i.Date);
        _ = builder.Property(i => i.DueDate);
        _ = builder.Property(i => i.TotalAmount).HasPrecision(18, 2);
        _ = builder.Property(i => i.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(i => i.SdiLotId).HasMaxLength(PassiveInvoice.ShortTextMaxLength);
        _ = builder.Property(i => i.IsReconciled);
        _ = builder.Property(i => i.XmlPayload);
        _ = builder.Property(i => i.QrRawPayload);
        _ = builder.Property(i => i.DocumentType).HasMaxLength(10).IsRequired();
        _ = builder.Property(i => i.TotalNet).HasPrecision(18, 2);
        _ = builder.Property(i => i.TotalTax).HasPrecision(18, 2);
        _ = builder.Property(i => i.SplitPaymentTaxAmount).HasPrecision(18, 2);
        _ = builder.Property(i => i.StampDutyAmount).HasPrecision(18, 2);
        _ = builder.Property(i => i.WithholdingTaxAmount).HasPrecision(18, 2);
        _ = builder.Property(i => i.Withholdings);
        _ = builder.Property(i => i.PaymentStatus).HasMaxLength(30).IsRequired();
        _ = builder.Property(i => i.TotalPaid).HasPrecision(18, 2);
        _ = builder.Property(i => i.DocumentHash).HasMaxLength(PassiveInvoice.ShortTextMaxLength);
        _ = builder.Property(i => i.SdiFileName).HasMaxLength(PassiveInvoice.ShortTextMaxLength);
        _ = builder.Property(i => i.GlJournalEntryId);
        _ = builder.Property(i => i.ExchangeRate).HasPrecision(18, 6);
        _ = builder.Property(i => i.DeclarationOfIntentId);
        _ = builder.Property(i => i.CostAccountId);
        _ = builder.Property(i => i.CostAccountSource).HasMaxLength(20);
        _ = builder.Property(i => i.ApprovalStatus).HasMaxLength(30).IsRequired();
        _ = builder.Property(i => i.CostCenterId);
        _ = builder.Property(i => i.ApprovalWorkflowInstanceId);
        _ = builder.Property(i => i.ApprovalSubmittedBy);
        _ = builder.Property(i => i.ApprovalDecidedAt);
        _ = builder.Property(i => i.PurchaseOrderId);
        _ = builder.Property(i => i.MatchStatus).HasMaxLength(30);
        _ = builder.Property(i => i.ApprovalStatusBeforeBlock).HasMaxLength(30);
        _ = builder.Ignore(i => i.IsCreditNote);
        _ = builder.Ignore(i => i.AmountDue);
        _ = builder.Ignore(i => i.OpenAmount);
        _ = builder.Ignore(i => i.IsPaymentBlocked);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(i => i.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Contact>().WithMany().HasForeignKey(i => i.SupplierId).OnDelete(DeleteBehavior.Cascade);

        _ = builder.HasIndex(i => i.PaymentStatus);
        _ = builder.HasIndex(i => new { i.TenantId, i.Date });
        _ = builder.HasIndex(i => new { i.TenantId, i.DocumentHash }).IsUnique();
    }
}
