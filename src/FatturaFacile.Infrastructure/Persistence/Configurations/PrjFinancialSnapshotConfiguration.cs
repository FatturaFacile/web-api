// <copyright file="PrjFinancialSnapshotConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PrjFinancialSnapshot"/>.</summary>
public sealed class PrjFinancialSnapshotConfiguration : IEntityTypeConfiguration<PrjFinancialSnapshot>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PrjFinancialSnapshot> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("prj_financial_snapshots");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.ProjectId);
        _ = builder.Property(e => e.WbsNodeId);
        _ = builder.Property(e => e.SnapshotDate);
        _ = builder.Property(e => e.CurrencyCode).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.BudgetAtCompletion).HasPrecision(18, 4);
        _ = builder.Property(e => e.PlannedValue).HasPrecision(18, 4);
        _ = builder.Property(e => e.EarnedValue).HasPrecision(18, 4);
        _ = builder.Property(e => e.ActualCost).HasPrecision(18, 4);
        _ = builder.Property(e => e.CommittedCost).HasPrecision(18, 4);
        _ = builder.Property(e => e.CostVariance).HasPrecision(18, 4);
        _ = builder.Property(e => e.ScheduleVariance).HasPrecision(18, 4);
        _ = builder.Property(e => e.CostPerformanceIndex).HasPrecision(18, 4);
        _ = builder.Property(e => e.SchedulePerformanceIndex).HasPrecision(18, 4);
        _ = builder.Property(e => e.EstimateAtCompletion).HasPrecision(18, 4);
        _ = builder.Property(e => e.EstimateToComplete).HasPrecision(18, 4);
        _ = builder.Property(e => e.VarianceAtCompletion).HasPrecision(18, 4);
        _ = builder.Property(e => e.BudgetAbsorptionPercent).HasPrecision(10, 2);
        _ = builder.Property(e => e.RecognizedRevenue).HasPrecision(18, 4);
        _ = builder.Property(e => e.GrossMarginAmount).HasPrecision(18, 4);
        _ = builder.Property(e => e.GrossMarginPercent).HasPrecision(10, 2);
        _ = builder.Property(e => e.ManualEtcOverride).HasPrecision(18, 4);
        _ = builder.Property(e => e.SnapshotTrigger).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.CalculationVersion).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Reconciliation);
        _ = builder.HasIndex(e => new { e.TenantId, e.ProjectId, e.SnapshotDate });
        _ = builder.HasIndex(e => new { e.ProjectId, e.WbsNodeId, e.SnapshotDate });
    }
}
