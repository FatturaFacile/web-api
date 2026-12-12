// <copyright file="OpenBankingPaymentConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Treasury;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="OpenBankingPayment"/> to the Laravel table "open_banking_payments".
/// </summary>
public sealed class OpenBankingPaymentConfiguration : IEntityTypeConfiguration<OpenBankingPayment>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<OpenBankingPayment> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("open_banking_payments");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ConsentId).IsRequired();
        _ = builder.Property(e => e.PassiveInvoiceId);
        _ = builder.Property(e => e.DebtorIban).HasMaxLength(34).IsRequired();
        _ = builder.Property(e => e.CreditorIban).HasMaxLength(34).IsRequired();
        _ = builder.Property(e => e.CreditorName).HasMaxLength(OpenBankingPayment.TextMaxLength).IsRequired();
        _ = builder.Property(e => e.Amount).HasPrecision(18, 2);
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.RemittanceInformation).HasMaxLength(OpenBankingPayment.TextMaxLength);
        _ = builder.Property(e => e.ExternalPaymentId).HasMaxLength(OpenBankingConsent.ExternalIdMaxLength).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(OpenBankingPayment.StatusMaxLength).IsRequired();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<OpenBankingConsent>().WithMany().HasForeignKey(e => e.ConsentId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(e => e.PassiveInvoiceId);
    }
}
