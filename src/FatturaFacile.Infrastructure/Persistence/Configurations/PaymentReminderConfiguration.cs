// <copyright file="PaymentReminderConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps the payment reminders ("payment_reminders").
/// </summary>
public sealed class PaymentReminderConfiguration : IEntityTypeConfiguration<PaymentReminder>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<PaymentReminder> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("payment_reminders");
        _ = builder.Property(r => r.Locale).HasMaxLength(10);
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(r => r.TenantId);
        _ = builder.Property(r => r.InvoiceId);
        _ = builder.Property(r => r.Level);
        _ = builder.Property(r => r.Channel).HasMaxLength(20).IsRequired();
        _ = builder.Property(r => r.Recipient).HasMaxLength(PaymentReminder.RecipientMaxLength).IsRequired();
        _ = builder.Property(r => r.AmountDue).HasPrecision(15, 2);
        _ = builder.Property(r => r.DunningFee).HasPrecision(15, 2);
        _ = builder.Property(r => r.InterestRatePercent).HasPrecision(5, 2);
        _ = builder.Property(r => r.InterestAmount).HasPrecision(15, 2);
        _ = builder.Property(r => r.TotalClaimedAmount).HasPrecision(15, 2);
        _ = builder.Property(r => r.QrBillAttached);
        _ = builder.Property(r => r.QrReference).HasMaxLength(Invoice.QrReferenceMaxLength);
        _ = builder.Property(r => r.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(r => r.Error);
        _ = builder.Property(r => r.SentAt);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(r => r.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Invoice>().WithMany().HasForeignKey(r => r.InvoiceId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(r => new { r.InvoiceId, r.Level });
        _ = builder.HasIndex(r => r.TenantId);
    }
}
