// <copyright file="FinancialClosingRunConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="FinancialClosingRun"/> to "financial_closing_runs". The closing and retained earnings journals are plain
/// identifiers (no foreign key to the journal entries, as in Laravel).
/// </summary>
public sealed class FinancialClosingRunConfiguration : IEntityTypeConfiguration<FinancialClosingRun>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<FinancialClosingRun> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("financial_closing_runs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(r => r.TenantId);
        _ = builder.Property(r => r.CompanyId);
        _ = builder.Property(r => r.FiscalPeriodId);
        _ = builder.Property(r => r.ClosingType).HasMaxLength(50).IsRequired();
        _ = builder.Property(r => r.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(r => r.ClosingJournalId);
        _ = builder.Property(r => r.RetainedEarningsJournalId);
        _ = builder.Property(r => r.NetIncomeAmount).HasPrecision(18, 4);
        _ = builder.Property(r => r.ExecutedBy);
        _ = builder.Property(r => r.ExecutedAt);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(r => r.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<FiscalPeriod>().WithMany().HasForeignKey(r => r.FiscalPeriodId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(r => new { r.TenantId, r.FiscalPeriodId, r.ClosingType });
        _ = builder.HasIndex(r => r.CompanyId);
    }
}
