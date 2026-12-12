// <copyright file="PagoPaPaymentNoticeConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Treasury;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="PagoPaPaymentNotice"/> to the Laravel table "pagopa_payment_notices". The IUV is unique in the tenant.
/// </summary>
public sealed class PagoPaPaymentNoticeConfiguration : IEntityTypeConfiguration<PagoPaPaymentNotice>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PagoPaPaymentNotice> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("pagopa_payment_notices");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.InvoiceId);
        _ = builder.Property(e => e.ReferenceType).HasMaxLength(PagoPaPaymentNotice.ReferenceTypeMaxLength);
        _ = builder.Property(e => e.ReferenceId);
        _ = builder.Property(e => e.DebtorName).HasMaxLength(PagoPaPaymentNotice.DebtorNameMaxLength).IsRequired();
        _ = builder.Property(e => e.DebtorFiscalCode).HasMaxLength(PagoPaPaymentNotice.DebtorFiscalCodeMaxLength);
        _ = builder.Property(e => e.Amount).HasPrecision(15, 2);
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.DueDate).IsRequired();
        _ = builder.Property(e => e.Causale).HasMaxLength(PagoPaPaymentNotice.CausaleMaxLength).IsRequired();
        _ = builder.Property(e => e.Iuv).HasMaxLength(PagoPaPaymentNotice.IuvLength).IsRequired();
        _ = builder.Property(e => e.NoticeCode).HasMaxLength(PagoPaPaymentNotice.NoticeCodeLength).IsRequired();
        _ = builder.Property(e => e.CreditorFiscalCode).HasMaxLength(PagoPaPaymentNotice.CreditorFiscalCodeLength).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.PaidAt);
        _ = builder.Ignore(e => e.IsPending);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.Status);
        _ = builder.HasIndex(e => new { e.TenantId, e.Iuv }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.ReferenceType, e.ReferenceId });
    }
}
