// <copyright file="DepreciationRunConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="DepreciationRun"/> to the Laravel table "eam_depreciation_runs".</summary>
public sealed class DepreciationRunConfiguration : IEntityTypeConfiguration<DepreciationRun>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<DepreciationRun> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("eam_depreciation_runs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.RunNumber).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.PeriodCode).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.PeriodType).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.LedgerType).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.AssetsProcessedCount);
        _ = builder.Property(e => e.TotalDepreciationAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.FiscalPeriodId);
        _ = builder.Property(e => e.ExecutedByUserId);
        _ = builder.Property(e => e.ExecutedAt);
        _ = builder.Property(e => e.PostedAt);
        _ = builder.Property(e => e.SummaryMetricsJson);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.RunNumber }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.PeriodCode, e.PeriodType, e.LedgerType }).IsUnique();
    }
}
