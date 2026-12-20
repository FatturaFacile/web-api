// <copyright file="EbillTransmissionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.SwissEbill;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="EbillTransmission"/> to the Laravel table "ebill_transmissions".
/// </summary>
public sealed class EbillTransmissionConfiguration : IEntityTypeConfiguration<EbillTransmission>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<EbillTransmission> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("ebill_transmissions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.InvoiceId);
        _ = builder.Property(e => e.IssuerSettingId);
        _ = builder.Property(e => e.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.IdempotencyKey).HasMaxLength(80).IsRequired();
        _ = builder.Property(e => e.BillerId).HasMaxLength(17).IsRequired();
        _ = builder.Property(e => e.RecipientId).HasMaxLength(64).IsRequired();
        _ = builder.Property(e => e.InvoiceAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.ContactId);
        _ = builder.Property(e => e.SupersedesId);
        _ = builder.Property(e => e.ChannelType).HasMaxLength(20);
        _ = builder.Property(e => e.AttemptCount);
        _ = builder.Property(e => e.SixTransactionId).HasMaxLength(80);
        _ = builder.Property(e => e.SubmissionTimestamp);
        _ = builder.Property(e => e.DeliveredAt);
        _ = builder.Property(e => e.ApprovedAt);
        _ = builder.Property(e => e.ScheduledPaymentDate);
        _ = builder.Property(e => e.RejectedAt);
        _ = builder.Property(e => e.RejectionCode).HasMaxLength(40);
        _ = builder.Property(e => e.RejectionReason);
        _ = builder.Property(e => e.ErrorCode).HasMaxLength(EbillTransmission.ErrorCodeMaxLength);
        _ = builder.Property(e => e.ErrorDetails);
        _ = builder.Property(e => e.NextRetryAt);
        _ = builder.Property(e => e.PaidAt);
        _ = builder.Property(e => e.Camt054EntryId).HasColumnName("camt054_entry_id").HasMaxLength(120);
        _ = builder.Property(e => e.SettlementValueDate);
        _ = builder.Property(e => e.SettledAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.AmountDiscrepancy).HasPrecision(15, 2);
        _ = builder.Property(e => e.CancelledAt);
        _ = builder.Property(e => e.EbinterfaceVersion).HasMaxLength(40);
        _ = builder.Property(e => e.XmlPayload);
        _ = builder.Property(e => e.XmlSha256).HasMaxLength(64);
        _ = builder.Property(e => e.PdfSha256).HasMaxLength(64);
        _ = builder.Property(e => e.PdfSizeBytes);
        _ = builder.Property(e => e.BillerProfileId);
        _ = builder.Property(e => e.FallbackMethod).HasMaxLength(30);
        _ = builder.Property(e => e.FallbackExecutedAt);
        _ = builder.Property(e => e.FallbackReference).HasMaxLength(120);
        _ = builder.Property(e => e.ViewedAt);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Invoice>().WithMany().HasForeignKey(e => e.InvoiceId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Contact>().WithMany().HasForeignKey(e => e.ContactId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(e => e.IdempotencyKey).IsUnique();
        _ = builder.HasIndex(e => e.SixTransactionId);
        _ = builder.HasIndex(e => new { e.Status, e.NextRetryAt });
        _ = builder.HasIndex(e => e.IssuerSettingId);
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
        _ = builder.HasIndex(e => new { e.TenantId, e.InvoiceId });
    }
}
