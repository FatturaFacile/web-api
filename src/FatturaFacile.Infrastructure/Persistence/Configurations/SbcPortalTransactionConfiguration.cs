// <copyright file="SbcPortalTransactionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales.BoundedContext;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="SbcPortalTransaction"/> to "sbc_portal_transactions". The tenant cascades on delete.
/// </summary>
public sealed class SbcPortalTransactionConfiguration : IEntityTypeConfiguration<SbcPortalTransaction>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SbcPortalTransaction> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sbc_portal_transactions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId).HasColumnName("tenant_id");
        _ = builder.Property(e => e.DossierId).HasColumnName("dossier_id");
        _ = builder.Property(e => e.DdtInvoiceId).HasColumnName("ddt_invoice_id");
        _ = builder.Property(e => e.TransactionCode).HasColumnName("transaction_code").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.TransactionType).HasColumnName("transaction_type").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.PaymentProvider).HasColumnName("payment_provider").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.Amount).HasColumnName("amount").HasPrecision(18, 2);
        _ = builder.Property(e => e.Currency).HasColumnName("currency").HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.OpenBalanceAfter).HasColumnName("open_balance_after").HasPrecision(18, 2);
        _ = builder.Property(e => e.QrBillReference).HasColumnName("qr_bill_reference").HasMaxLength(255);
        _ = builder.Property(e => e.PaymentReference).HasColumnName("payment_reference").HasMaxLength(255);
        _ = builder.Property(e => e.SupportSubject).HasColumnName("support_subject").HasMaxLength(255);
        _ = builder.Property(e => e.SupportStatus).HasColumnName("support_status").HasMaxLength(255);
        _ = builder.Property(e => e.SettledAt).HasColumnName("settled_at");
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.TenantId);
    }
}
