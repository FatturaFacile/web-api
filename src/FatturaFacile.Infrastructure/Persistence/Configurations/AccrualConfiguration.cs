// <copyright file="AccrualConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="Accrual"/> to the Laravel table "gl_accruals". The older "accrual_entries" table was never written and is not
/// ported.
/// </summary>
public sealed class AccrualConfiguration : IEntityTypeConfiguration<Accrual>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<Accrual> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("gl_accruals");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(a => a.TenantId);
        _ = builder.Property(a => a.FiscalYearId);
        _ = builder.Property(a => a.AccrualType).HasMaxLength(JournalTypes.ClassifierMaxLength).IsRequired();
        _ = builder.Property(a => a.SourceType).HasMaxLength(JournalTypes.ClassifierMaxLength).IsRequired();
        _ = builder.Property(a => a.SourceDocumentType).HasMaxLength(JournalTypes.SourceTypeMaxLength);
        _ = builder.Property(a => a.SourceDocumentId);
        _ = builder.Property(a => a.SourceLineId);
        _ = builder.Property(a => a.SourceDocumentNumber).HasMaxLength(Accrual.DescriptionMaxLength);
        _ = builder.Property(a => a.Currency).HasMaxLength(JournalLine.CurrencyLength);
        _ = builder.Property(a => a.Description).HasMaxLength(Accrual.DescriptionMaxLength).IsRequired();
        _ = builder.Property(a => a.TotalAmount).HasPrecision(18, Accrual.AmountDecimals);
        _ = builder.Property(a => a.CoverageStart);
        _ = builder.Property(a => a.CoverageEnd);
        _ = builder.Property(a => a.CutoffDate);
        _ = builder.Property(a => a.CoverageDays);
        _ = builder.Property(a => a.AccruedDays);
        _ = builder.Property(a => a.PeriodDays);
        _ = builder.Property(a => a.RecognizedAmount).HasPrecision(18, Accrual.AmountDecimals);
        _ = builder.Property(a => a.Amount).HasPrecision(18, Accrual.AmountDecimals);
        _ = builder.Property(a => a.IncomeStatementAccountId).IsRequired();
        _ = builder.Property(a => a.BalanceSheetAccountId).IsRequired();
        _ = builder.Property(a => a.CostCenterId);
        _ = builder.Property(a => a.JournalEntryId);
        _ = builder.Property(a => a.ReversalDate);
        _ = builder.Property(a => a.ReversalJournalEntryId);
        _ = builder.Property(a => a.Status).HasMaxLength(AccrualItemStatuses.MaxLength).IsRequired();

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(a => a.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<LedgerAccount>().WithMany().HasForeignKey(a => a.IncomeStatementAccountId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasOne<LedgerAccount>().WithMany().HasForeignKey(a => a.BalanceSheetAccountId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(a => a.TenantId);
        _ = builder.HasIndex(a => new { a.SourceType, a.SourceLineId, a.CutoffDate });
    }
}
