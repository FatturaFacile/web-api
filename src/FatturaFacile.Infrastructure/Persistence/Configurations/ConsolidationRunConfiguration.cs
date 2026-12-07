// <copyright file="ConsolidationRunConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="ConsolidationRun"/> to the Laravel table "gl_consolidation_runs": the runs go with their group, the snapshots are JSON text.
/// </summary>
public sealed class ConsolidationRunConfiguration : IEntityTypeConfiguration<ConsolidationRun>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ConsolidationRun> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("gl_consolidation_runs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(r => r.TenantId);
        _ = builder.Property(r => r.GroupId).IsRequired();
        _ = builder.Property(r => r.FiscalPeriodId).IsRequired();
        _ = builder.Property(r => r.YearStart);
        _ = builder.Property(r => r.PeriodStart);
        _ = builder.Property(r => r.PeriodEnd);
        _ = builder.Property(r => r.Version);
        _ = builder.Property(r => r.Status).HasMaxLength(ConsolidationVocabulary.ValueMaxLength).IsRequired();
        _ = builder.Property(r => r.GroupCurrency).HasMaxLength(ConsolidationGroup.CurrencyLength).IsRequired();
        _ = builder.Property(r => r.InputFingerprint).HasMaxLength(100).IsRequired();
        _ = builder.Property(r => r.MembersSnapshotJson).HasColumnName("members_snapshot").IsRequired();
        _ = builder.Property(r => r.MappingsSnapshotJson).HasColumnName("mappings_snapshot").IsRequired();
        _ = builder.Property(r => r.RatesJson).HasColumnName("rates").IsRequired();
        _ = builder.Property(r => r.WarningsJson).HasColumnName("warnings").IsRequired();
        _ = builder.Property(r => r.TotalsJson).HasColumnName("totals").IsRequired();
        _ = builder.Property(r => r.InputsSnapshotJson).HasColumnName("inputs_snapshot").IsRequired();
        _ = builder.Property(r => r.LockedAt);
        _ = builder.Property(r => r.LockedBy);
        _ = builder.Ignore(r => r.IsLocked);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(r => r.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<ConsolidationGroup>().WithMany().HasForeignKey(r => r.GroupId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(r => r.TenantId);
        _ = builder.HasIndex(r => new { r.GroupId, r.FiscalPeriodId, r.Version });
    }
}
