// <copyright file="PaymentApprovalConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Treasury;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="PaymentApproval"/> to the Laravel table "payment_approvals".
/// </summary>
public sealed class PaymentApprovalConfiguration : IEntityTypeConfiguration<PaymentApproval>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PaymentApproval> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("payment_approvals");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.PaymentBatchId).IsRequired();
        _ = builder.Property(e => e.ApproverUserId).IsRequired();
        _ = builder.Property(e => e.ApprovalTier);
        _ = builder.Property(e => e.SignatureHash).HasMaxLength(128);
        _ = builder.Property(e => e.IpAddress).HasMaxLength(45);
        _ = builder.Property(e => e.Decision).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.DecisionReason);
        _ = builder.Property(e => e.ApprovedAt);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<PaymentBatch>().WithMany().HasForeignKey(e => e.PaymentBatchId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.PaymentBatchId);
    }
}
