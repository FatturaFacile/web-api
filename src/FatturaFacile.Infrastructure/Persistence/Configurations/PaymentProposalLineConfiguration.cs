// <copyright file="PaymentProposalLineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Treasury;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="PaymentProposalLine"/> to the Laravel table "treasury_payment_proposal_lines".
/// </summary>
public sealed class PaymentProposalLineConfiguration : IEntityTypeConfiguration<PaymentProposalLine>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PaymentProposalLine> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("treasury_payment_proposal_lines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.PaymentProposalId).IsRequired();
        _ = builder.Property(e => e.PassiveInvoiceId).IsRequired();
        _ = builder.Property(e => e.SupplierId).IsRequired();
        _ = builder.Property(e => e.SelectionReason).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.DueDate);
        _ = builder.Property(e => e.DiscountDeadline);
        _ = builder.Property(e => e.OpenAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.DiscountAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.Amount).HasPrecision(15, 2);
        _ = builder.Property(e => e.DiscountPaymentId);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<PaymentProposal>().WithMany().HasForeignKey(e => e.PaymentProposalId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<PassiveInvoice>().WithMany().HasForeignKey(e => e.PassiveInvoiceId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasOne<Contact>().WithMany().HasForeignKey(e => e.SupplierId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(e => e.PaymentProposalId);
        _ = builder.HasIndex(e => e.PassiveInvoiceId);
    }
}
