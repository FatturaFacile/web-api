// <copyright file="PrjEvmSnapshotConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PrjEvmSnapshot"/>.</summary>
public sealed class PrjEvmSnapshotConfiguration : IEntityTypeConfiguration<PrjEvmSnapshot>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PrjEvmSnapshot> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("prj_evm_snapshots");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.ProjectId);
        _ = builder.Property(e => e.SnapshotDate);
        _ = builder.Property(e => e.PercentComplete).HasPrecision(7, 2);
        _ = builder.Property(e => e.PlannedPercentComplete).HasPrecision(7, 2);
        _ = builder.Property(e => e.BudgetAtCompletion).HasPrecision(18, 2);
        _ = builder.Property(e => e.PlannedValue).HasPrecision(18, 2);
        _ = builder.Property(e => e.EarnedValue).HasPrecision(18, 2);
        _ = builder.Property(e => e.ActualCost).HasPrecision(18, 2);
        _ = builder.Property(e => e.CostVariance).HasPrecision(18, 2);
        _ = builder.Property(e => e.ScheduleVariance).HasPrecision(18, 2);
        _ = builder.Property(e => e.CostPerformanceIndex).HasPrecision(18, 4);
        _ = builder.Property(e => e.SchedulePerformanceIndex).HasPrecision(18, 4);
        _ = builder.Property(e => e.EstimateAtCompletion).HasPrecision(18, 2);
        _ = builder.Property(e => e.EstimateToComplete).HasPrecision(18, 2);
        _ = builder.Property(e => e.VarianceAtCompletion).HasPrecision(18, 2);
        _ = builder.Property(e => e.HealthStatus).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.CalculatedBy);
        _ = builder.HasIndex(e => new { e.TenantId, e.ProjectId, e.SnapshotDate }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
