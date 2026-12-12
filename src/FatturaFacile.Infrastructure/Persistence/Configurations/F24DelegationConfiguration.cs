// <copyright file="F24DelegationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Treasury;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="F24Delegation"/> to the Laravel table "f24_delegations".</summary>
public sealed class F24DelegationConfiguration : IEntityTypeConfiguration<F24Delegation>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<F24Delegation> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("f24_delegations");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.BankAccountId);
        _ = builder.Property(e => e.TaxpayerFiscalCode).HasMaxLength(16).IsRequired();
        _ = builder.Property(e => e.TaxpayerName).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.TaxpayerFirstName).HasMaxLength(60);
        _ = builder.Property(e => e.TaxpayerBirthDate);
        _ = builder.Property(e => e.TaxpayerBirthPlace).HasMaxLength(40);
        _ = builder.Property(e => e.TaxpayerBirthProvince).HasMaxLength(2);
        _ = builder.Property(e => e.TaxpayerGender).HasMaxLength(1);
        _ = builder.Property(e => e.PaymentDate);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.TotalDebit).HasPrecision(18, 2);
        _ = builder.Property(e => e.TotalCredit).HasPrecision(18, 2);
        _ = builder.Property(e => e.TotalPayable).HasPrecision(18, 2);
        _ = builder.Property(e => e.FileName).HasMaxLength(120);
        _ = builder.Property(e => e.FileContent);
        _ = builder.Property(e => e.FileHash).HasMaxLength(64);
        _ = builder.Property(e => e.ValidatedAt);
        _ = builder.Property(e => e.GeneratedAt);
        _ = builder.Property(e => e.HasComplianceVisto);
        _ = builder.Property(e => e.ExportFormat).HasMaxLength(12);
        _ = builder.Property(e => e.EntratelFileName).HasMaxLength(120);
        _ = builder.Property(e => e.EntratelContent);
        _ = builder.Property(e => e.EntratelHash).HasMaxLength(64);
        _ = builder.Property(e => e.ExportedAt);
        _ = builder.Property(e => e.SubmittedAt);
        _ = builder.Property(e => e.SubmissionReference).HasMaxLength(80);
        _ = builder.Property(e => e.SettledAt);
        _ = builder.Property(e => e.RejectedAt);
        _ = builder.Property(e => e.RejectionReason).HasMaxLength(500);
        _ = builder.Property(e => e.QuietanzaDate);
        _ = builder.Property(e => e.QuietanzaProtocol).HasMaxLength(80);
        _ = builder.Property(e => e.QuietanzaBankReference).HasMaxLength(80);
        _ = builder.Property(e => e.QuietanzaFileName).HasMaxLength(255);
        _ = builder.Property(e => e.QuietanzaFilePath).HasMaxLength(255);
        _ = builder.Property(e => e.SettlementJournalId);
        _ = builder.Property(e => e.CompensationJournalId);
        _ = builder.Property(e => e.SettledBy);
        _ = builder.HasIndex(e => e.Status);
        _ = builder.HasIndex(e => new { e.TenantId, e.PaymentDate });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
