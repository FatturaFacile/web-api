// <copyright file="PayablePaymentRunOffsetConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Payables;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="PayablePaymentRunOffset"/> to "ap_payment_run_offsets"; the offsets go with their run on delete.
/// </summary>
public sealed class PayablePaymentRunOffsetConfiguration : IEntityTypeConfiguration<PayablePaymentRunOffset>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PayablePaymentRunOffset> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("ap_payment_run_offsets");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.PaymentRunId).IsRequired();
        _ = builder.Property(e => e.DebitItemId).IsRequired();
        _ = builder.Property(e => e.CreditItemId).IsRequired();
        _ = builder.Property(e => e.Amount).HasPrecision(18, 2);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<PayablePaymentRun>().WithMany().HasForeignKey(e => e.PaymentRunId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.PaymentRunId);
    }
}
