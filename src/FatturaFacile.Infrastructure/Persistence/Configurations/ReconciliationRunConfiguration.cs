// <copyright file="ReconciliationRunConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="ReconciliationRun"/> to the Laravel table "reconciliation_runs".
/// </summary>
public sealed class ReconciliationRunConfiguration : IEntityTypeConfiguration<ReconciliationRun>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ReconciliationRun> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("reconciliation_runs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(r => r.TenantId);
        _ = builder.Property(r => r.CompanyId);
        _ = builder.Property(r => r.ReconciliationType).HasMaxLength(ReconciliationTypes.MaxLength).IsRequired();
        _ = builder.Property(r => r.PeriodId);
        _ = builder.Property(r => r.AccountId).IsRequired();
        _ = builder.Property(r => r.Status).HasMaxLength(ReconciliationTypes.MaxLength).IsRequired();
        _ = builder.Property(r => r.GlBalance).HasPrecision(18, ReconciliationRun.AmountDecimals);
        _ = builder.Property(r => r.SubledgerBalance).HasPrecision(18, ReconciliationRun.AmountDecimals);
        _ = builder.Property(r => r.VarianceAmount).HasPrecision(18, ReconciliationRun.AmountDecimals);
        _ = builder.Property(r => r.ReconciledBy);
        _ = builder.Property(r => r.ReconciledAt);
        _ = builder.Property(r => r.Notes);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(r => r.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<LedgerAccount>().WithMany().HasForeignKey(r => r.AccountId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(r => new { r.TenantId, r.ReconciliationType });
    }
}
