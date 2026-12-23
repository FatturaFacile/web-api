// <copyright file="PagoPaRtReceiptConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PagoPaEbillHub;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PagoPaRtReceipt"/> to the pagopa_rt_receipts table.</summary>
public sealed class PagoPaRtReceiptConfiguration : IEntityTypeConfiguration<PagoPaRtReceipt>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PagoPaRtReceipt> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("pagopa_rt_receipts");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ConfigId);
        _ = builder.Property(e => e.DebtPositionId);
        _ = builder.Property(e => e.InstallmentId);
        _ = builder.Property(e => e.Iuv).HasMaxLength(35).IsRequired();
        _ = builder.Property(e => e.NoticeNumber).HasMaxLength(18);
        _ = builder.Property(e => e.Ccp).HasMaxLength(35).IsRequired();
        _ = builder.Property(e => e.PspId).HasMaxLength(255);
        _ = builder.Property(e => e.PspName).HasMaxLength(255);
        _ = builder.Property(e => e.PaymentChannel).HasMaxLength(255);
        _ = builder.Property(e => e.PaidAmountCents);
        _ = builder.Property(e => e.FeeCents);
        _ = builder.Property(e => e.PaymentTimestamp);
        _ = builder.Property(e => e.RawPayload);
        _ = builder.Property(e => e.PaymentId).HasMaxLength(120);
        _ = builder.Property(e => e.LedgerEntryId);
        _ = builder.Property(e => e.ReconciliationStatus).HasMaxLength(20).IsRequired();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<PagoPaIntermediaryConfig>().WithMany().HasForeignKey(e => e.ConfigId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<PagoPaDebtPosition>().WithMany().HasForeignKey(e => e.DebtPositionId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<PagoPaInstallment>().WithMany().HasForeignKey(e => e.InstallmentId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(e => new { e.ConfigId, e.Iuv, e.Ccp }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.ReconciliationStatus });
    }
}
