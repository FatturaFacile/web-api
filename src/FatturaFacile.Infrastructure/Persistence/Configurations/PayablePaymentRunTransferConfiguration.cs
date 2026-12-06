// <copyright file="PayablePaymentRunTransferConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Payables;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="PayablePaymentRunTransfer"/> to "ap_payment_run_transfers"; the transfers go with their run on delete.
/// </summary>
public sealed class PayablePaymentRunTransferConfiguration : IEntityTypeConfiguration<PayablePaymentRunTransfer>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PayablePaymentRunTransfer> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("ap_payment_run_transfers");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.PaymentRunId).IsRequired();
        _ = builder.Property(e => e.SupplierId).IsRequired();
        _ = builder.Property(e => e.CreditorIban);
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.GrossAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.SkontoAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.CreditNettedAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.Amount).HasPrecision(18, 2);
        _ = builder.Property(e => e.ItemsCount);
        _ = builder.Property(e => e.Reference).HasMaxLength(PayablePaymentRunTransfer.ReferenceMaxLength);
        _ = builder.Property(e => e.Status).HasMaxLength(30).IsRequired();

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<PayablePaymentRun>().WithMany().HasForeignKey(e => e.PaymentRunId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.PaymentRunId);
    }
}
