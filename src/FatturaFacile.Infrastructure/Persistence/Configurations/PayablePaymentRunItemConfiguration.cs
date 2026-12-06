// <copyright file="PayablePaymentRunItemConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Payables;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="PayablePaymentRunItem"/> to "ap_payment_run_items"; the rows go with their run or open item on delete.
/// </summary>
public sealed class PayablePaymentRunItemConfiguration : IEntityTypeConfiguration<PayablePaymentRunItem>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PayablePaymentRunItem> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("ap_payment_run_items");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.PaymentRunId).IsRequired();
        _ = builder.Property(e => e.OpenItemId).IsRequired();
        _ = builder.Property(e => e.TransferId);
        _ = builder.Property(e => e.SupplierId).IsRequired();
        _ = builder.Property(e => e.Kind).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.SelectionReason).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.OpenAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.SkontoPercentage).HasPrecision(5, 2);
        _ = builder.Property(e => e.SkontoDeadline);
        _ = builder.Property(e => e.SkontoAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.CreditAppliedAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.CashAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.CreditUsedAmount).HasPrecision(18, 2);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<PayablePaymentRun>().WithMany().HasForeignKey(e => e.PaymentRunId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<PayableOpenItem>().WithMany().HasForeignKey(e => e.OpenItemId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.PaymentRunId);
        _ = builder.HasIndex(e => e.OpenItemId);
    }
}
