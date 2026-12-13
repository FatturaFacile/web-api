// <copyright file="DirectDebitMandateConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CollectionRemittances;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="DirectDebitMandate"/> to the Laravel table "direct_debit_mandates".</summary>
public sealed class DirectDebitMandateConfiguration : IEntityTypeConfiguration<DirectDebitMandate>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<DirectDebitMandate> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("direct_debit_mandates");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CustomerId);
        _ = builder.Property(e => e.CompanyBankAccountId);
        _ = builder.Property(e => e.SchemeType).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.UniqueMandateReference).HasMaxLength(35).IsRequired();
        _ = builder.Property(e => e.CreditorIdentifier).HasMaxLength(35).IsRequired();
        _ = builder.Property(e => e.DebtorIban).HasMaxLength(34).IsRequired();
        _ = builder.Property(e => e.DebtorBic).HasMaxLength(11);
        _ = builder.Property(e => e.DebtorName).HasMaxLength(140).IsRequired();
        _ = builder.Property(e => e.DebtorAddress).HasMaxLength(500);
        _ = builder.Property(e => e.SequenceType).HasMaxLength(4).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.SignedAt);
        _ = builder.Property(e => e.SignedMandateDocumentPath).HasMaxLength(255);
        _ = builder.Property(e => e.SignedMandateDocumentSha256).HasMaxLength(64);
        _ = builder.Property(e => e.RevokedAt);
        _ = builder.Property(e => e.RevocationReason).HasMaxLength(255);
        _ = builder.Property(e => e.LastCollectionDate);
        _ = builder.Property(e => e.EsrQrrReferencePrefix).HasMaxLength(20);
        _ = builder.Property(e => e.BankMandateRegistered);
        _ = builder.Property(e => e.DebtorIsBusiness);
        _ = builder.Property(e => e.EbillDirectDebitActive);
        _ = builder.Property(e => e.EbillTransitionStatus).HasMaxLength(20);
        _ = builder.Ignore(e => e.IsCollectable);
        _ = builder.HasIndex(e => new { e.TenantId, e.UniqueMandateReference }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.CustomerId, e.Status });
        _ = builder.HasIndex(e => new { e.TenantId, e.SchemeType, e.Status });
    }
}
