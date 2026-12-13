// <copyright file="CollectionRemittanceBatchConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CollectionRemittances;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CollectionRemittanceBatch"/> to the Laravel table "collection_remittance_batches".</summary>
public sealed class CollectionRemittanceBatchConfiguration : IEntityTypeConfiguration<CollectionRemittanceBatch>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CollectionRemittanceBatch> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("collection_remittance_batches");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyBankAccountId);
        _ = builder.Property(e => e.BankCreditLineId);
        _ = builder.Property(e => e.BatchNumber);
        _ = builder.Property(e => e.RemittanceDate);
        _ = builder.Property(e => e.ExecutionDate);
        _ = builder.Property(e => e.BatchType).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.AccountingMode).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(24).IsRequired();
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.TotalAmount).HasPrecision(16, 2);
        _ = builder.Property(e => e.AdvancePercentage).HasPrecision(6, 2);
        _ = builder.Property(e => e.AdvanceAmount).HasPrecision(16, 2);
        _ = builder.Property(e => e.CreditLineLimitUsed).HasPrecision(16, 2);
        _ = builder.Property(e => e.AccruedInterestEstimate).HasPrecision(14, 2);
        _ = builder.Property(e => e.CommissionAmount).HasPrecision(14, 2);
        _ = builder.Property(e => e.GraceDays);
        _ = builder.Property(e => e.CreditorIdentifier).HasMaxLength(35);
        _ = builder.Property(e => e.SiaCode).HasMaxLength(5);
        _ = builder.Property(e => e.FactorName).HasMaxLength(140);
        _ = builder.Property(e => e.FactorIban).HasMaxLength(34);
        _ = builder.Property(e => e.Pain008Version).HasMaxLength(8);
        _ = builder.Property(e => e.GeneratedFilePath).HasMaxLength(255);
        _ = builder.Property(e => e.GeneratedFileName).HasMaxLength(160);
        _ = builder.Property(e => e.GeneratedFileSha256).HasMaxLength(64);
        _ = builder.Property(e => e.AssifactXmlFilePath).HasMaxLength(255);
        _ = builder.Property(e => e.FatturapaCessionXmlPath).HasMaxLength(255);
        _ = builder.Property(e => e.CessionBordereauPath).HasMaxLength(255);
        _ = builder.Property(e => e.PresentationJournalEntryId);
        _ = builder.HasOne<BankCreditLine>().WithMany().HasForeignKey(e => e.BankCreditLineId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(e => new { e.TenantId, e.BatchNumber }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
        _ = builder.HasIndex(e => new { e.TenantId, e.CompanyBankAccountId, e.BatchType });
    }
}
