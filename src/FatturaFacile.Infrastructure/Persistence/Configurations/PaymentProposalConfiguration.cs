// <copyright file="PaymentProposalConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Treasury;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="PaymentProposal"/> to the Laravel table "treasury_payment_proposals". The number is unique in the tenant.
/// </summary>
public sealed class PaymentProposalConfiguration : IEntityTypeConfiguration<PaymentProposal>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PaymentProposal> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("treasury_payment_proposals");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ProposalNumber).HasMaxLength(PaymentProposal.NumberMaxLength).IsRequired();
        _ = builder.Property(e => e.BankAccountId).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Format).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.ExecutionDate).IsRequired();
        _ = builder.Property(e => e.DueUntil).IsRequired();
        _ = builder.Property(e => e.IncludeDiscounts);
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.TotalAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.TotalDiscount).HasPrecision(15, 2);
        _ = builder.Property(e => e.ItemCount);
        _ = builder.Property(e => e.ApprovedBy);
        _ = builder.Property(e => e.ApprovedAt);
        _ = builder.Property(e => e.RejectionReason).HasMaxLength(PaymentProposal.ReasonMaxLength);
        _ = builder.Property(e => e.PaymentBatchId);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<BankAccount>().WithMany().HasForeignKey(e => e.BankAccountId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(e => new { e.TenantId, e.ProposalNumber }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
    }
}
