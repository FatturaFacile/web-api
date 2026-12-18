// <copyright file="PrjRevenueRecognitionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PrjRevenueRecognition"/>.</summary>
public sealed class PrjRevenueRecognitionConfiguration : IEntityTypeConfiguration<PrjRevenueRecognition>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PrjRevenueRecognition> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("prj_revenue_recognitions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.ProjectId);
        _ = builder.Property(e => e.AccountingPeriodDate);
        _ = builder.Property(e => e.RecognitionMethod).HasMaxLength(32);
        _ = builder.Property(e => e.ContractValue).HasPrecision(18, 4);
        _ = builder.Property(e => e.CumulativeActualCost).HasPrecision(18, 4);
        _ = builder.Property(e => e.EstimatedTotalCostEac).HasPrecision(18, 4);
        _ = builder.Property(e => e.CostCompletionPercentage).HasPrecision(8, 4);
        _ = builder.Property(e => e.CumulativeRecognizedRevenue).HasPrecision(18, 4);
        _ = builder.Property(e => e.PeriodRevenueAdjustment).HasPrecision(18, 4);
        _ = builder.Property(e => e.CumulativeBilledRevenue).HasPrecision(18, 4);
        _ = builder.Property(e => e.ContractAssetBalance).HasPrecision(18, 4);
        _ = builder.Property(e => e.PeriodContractAssetAdjustment).HasPrecision(18, 4);
        _ = builder.Property(e => e.CumulativeCostOfRevenue).HasPrecision(18, 4);
        _ = builder.Property(e => e.PeriodCostOfRevenue).HasPrecision(18, 4);
        _ = builder.Property(e => e.IsPostedToGl);
        _ = builder.Property(e => e.PostedAt);
        _ = builder.Property(e => e.RecognizedBy);
        _ = builder.HasIndex(e => new { e.TenantId, e.ProjectId, e.AccountingPeriodDate }).IsUnique();
    }
}
