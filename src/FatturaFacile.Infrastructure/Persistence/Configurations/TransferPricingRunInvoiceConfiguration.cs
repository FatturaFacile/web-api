// <copyright file="TransferPricingRunInvoiceConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.TransferPricing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="TransferPricingRunInvoice"/> to "tp_run_invoices".</summary>
public sealed class TransferPricingRunInvoiceConfiguration : IEntityTypeConfiguration<TransferPricingRunInvoice>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<TransferPricingRunInvoice> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("tp_run_invoices");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(i => i.TenantId);
        _ = builder.Property(i => i.RunId);
        _ = builder.Property(i => i.AgreementId);
        _ = builder.Property(i => i.RecipientTenantId);
        _ = builder.Property(i => i.ActiveInvoiceId);
        _ = builder.Property(i => i.ActiveInvoiceNumber).HasMaxLength(255);
        _ = builder.Property(i => i.PassiveInvoiceId);
        _ = builder.Property(i => i.TransactionLinkId);
        _ = builder.Property(i => i.CreditNoteId);
        _ = builder.Property(i => i.Status).HasMaxLength(12).IsRequired();
        _ = builder.Property(i => i.NetAmount).HasPrecision(18, 2);
        _ = builder.Property(i => i.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(i => i.ErrorMessage).HasMaxLength(1000);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(i => i.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<TransferPricingRun>().WithMany().HasForeignKey(i => i.RunId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(i => i.RunId);
        _ = builder.HasIndex(i => new { i.TenantId, i.AgreementId });
    }
}
