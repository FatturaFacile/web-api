// <copyright file="PrjWipValuationRunConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PrjWipValuationRun"/>.</summary>
public sealed class PrjWipValuationRunConfiguration : IEntityTypeConfiguration<PrjWipValuationRun>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PrjWipValuationRun> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("prj_wip_valuation_runs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.ProjectId);
        _ = builder.Property(e => e.RevenueRecognitionId);
        _ = builder.Property(e => e.PeriodEndDate);
        _ = builder.Property(e => e.ValuationMethod).HasMaxLength(48).IsRequired();
        _ = builder.Property(e => e.AccountingStandard).HasMaxLength(32).IsRequired();
        _ = builder.Property(e => e.CumulativeActualCostToDate).HasPrecision(18, 4);
        _ = builder.Property(e => e.EstimatedTotalCostAtCompletion).HasPrecision(18, 4);
        _ = builder.Property(e => e.CompletionRatio).HasPrecision(12, 6);
        _ = builder.Property(e => e.RecognizedRevenueToDate).HasPrecision(18, 4);
        _ = builder.Property(e => e.BilledToDate).HasPrecision(18, 4);
        _ = builder.Property(e => e.WipAssetOrDeferredRevenueDiff).HasPrecision(18, 4);
        _ = builder.Property(e => e.ExpectedLossProvision).HasPrecision(18, 4);
        _ = builder.Property(e => e.GlJournalEntryId);
        _ = builder.Property(e => e.Status).HasMaxLength(16).IsRequired();
        _ = builder.Property(e => e.RunBy);
        _ = builder.HasIndex(e => new { e.TenantId, e.ProjectId, e.PeriodEndDate }).IsUnique();
    }
}
