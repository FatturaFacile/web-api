// <copyright file="JournalLineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="JournalLine"/> to the Laravel table "journal_lines". The VAT code and the project are plain columns: those tables
/// are not ported.
/// </summary>
public sealed class JournalLineConfiguration : IEntityTypeConfiguration<JournalLine>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<JournalLine> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("journal_lines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(l => l.TenantId);
        _ = builder.Property(l => l.JournalEntryId).IsRequired();
        _ = builder.Property(l => l.PostingDate);
        _ = builder.Property(l => l.LineNumber);
        _ = builder.Property(l => l.AccountId).IsRequired();
        _ = builder.Property(l => l.CostCenterId);
        _ = builder.Property(l => l.ProfitCenterId);
        _ = builder.Property(l => l.ProjectId);
        _ = builder.Property(l => l.PartnerType).HasMaxLength(JournalLine.ReferenceMaxLength);
        _ = builder.Property(l => l.PartnerId);
        _ = builder.Property(l => l.Description).HasMaxLength(JournalTypes.LineDescriptionMaxLength).IsRequired();
        _ = builder.Property(l => l.DebitAmount).HasPrecision(18, JournalLine.AmountDecimals);
        _ = builder.Property(l => l.CreditAmount).HasPrecision(18, JournalLine.AmountDecimals);
        _ = builder.Property(l => l.Currency).HasMaxLength(JournalLine.CurrencyLength).IsRequired();
        _ = builder.Property(l => l.ExchangeRate).HasPrecision(18, JournalLine.RateDecimals);
        _ = builder.Property(l => l.AmountInFunctionalCurrency).HasPrecision(18, JournalLine.AmountDecimals);
        _ = builder.Property(l => l.FunctionalDebit).HasPrecision(18, JournalLine.AmountDecimals);
        _ = builder.Property(l => l.FunctionalCredit).HasPrecision(18, JournalLine.AmountDecimals);
        _ = builder.Property(l => l.VatCodeId);
        _ = builder.Property(l => l.VatBaseAmount).HasPrecision(18, JournalLine.AmountDecimals);
        _ = builder.Property(l => l.VatTaxAmount).HasPrecision(18, JournalLine.AmountDecimals);
        _ = builder.Property(l => l.VatRatePercent).HasPrecision(9, 2);
        _ = builder.Property(l => l.VatTreatment).HasMaxLength(JournalLine.ReferenceMaxLength);
        _ = builder.Property(l => l.IsCleared);
        _ = builder.Property(l => l.ClearingReference).HasMaxLength(JournalLine.ReferenceMaxLength);
        _ = builder.Property(l => l.CompetenceStartDate);
        _ = builder.Property(l => l.CompetenceEndDate);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(l => l.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<JournalEntry>().WithMany().HasForeignKey(l => l.JournalEntryId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasOne<LedgerAccount>().WithMany().HasForeignKey(l => l.AccountId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasOne<CostCenter>().WithMany().HasForeignKey(l => l.CostCenterId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<ProfitCenter>().WithMany().HasForeignKey(l => l.ProfitCenterId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(l => new { l.JournalEntryId, l.LineNumber });
        _ = builder.HasIndex(l => l.AccountId);
        _ = builder.HasIndex(l => l.PartnerId);
        _ = builder.HasIndex(l => l.ProjectId);
        _ = builder.HasIndex(l => l.TenantId);
    }
}
