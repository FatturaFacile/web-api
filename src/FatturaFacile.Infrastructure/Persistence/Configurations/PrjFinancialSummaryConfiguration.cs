// <copyright file="PrjFinancialSummaryConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PrjFinancialSummary"/>.</summary>
public sealed class PrjFinancialSummaryConfiguration : IEntityTypeConfiguration<PrjFinancialSummary>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PrjFinancialSummary> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("prj_financial_summaries");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.ProjectId);
        _ = builder.Property(e => e.TotalContractRevenue).HasPrecision(18, 2);
        _ = builder.Property(e => e.TotalInvoicedRevenue).HasPrecision(18, 2);
        _ = builder.Property(e => e.TotalRecognizedRevenue).HasPrecision(18, 2);
        _ = builder.Property(e => e.ActualMaterialCost).HasPrecision(18, 2);
        _ = builder.Property(e => e.ActualLabourCost).HasPrecision(18, 2);
        _ = builder.Property(e => e.ActualSupplierCost).HasPrecision(18, 2);
        _ = builder.Property(e => e.ActualFleetCost).HasPrecision(18, 2);
        _ = builder.Property(e => e.ActualExpenseCost).HasPrecision(18, 2);
        _ = builder.Property(e => e.TotalActualCost).HasPrecision(18, 2);
        _ = builder.Property(e => e.CommittedPoCost).HasPrecision(18, 2);
        _ = builder.Property(e => e.GrossProfitAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.GrossProfitPercentage).HasPrecision(7, 2);
        _ = builder.Property(e => e.PlannedValue).HasPrecision(18, 2);
        _ = builder.Property(e => e.EarnedValue).HasPrecision(18, 2);
        _ = builder.Property(e => e.BudgetAtCompletion).HasPrecision(18, 2);
        _ = builder.Property(e => e.CostPerformanceIndex).HasPrecision(7, 2);
        _ = builder.Property(e => e.SchedulePerformanceIndex).HasPrecision(7, 2);
        _ = builder.Property(e => e.EstimateAtCompletion).HasPrecision(18, 2);
        _ = builder.Property(e => e.EstimateToComplete).HasPrecision(18, 2);
        _ = builder.Property(e => e.VarianceAtCompletion).HasPrecision(18, 2);
        _ = builder.Property(e => e.LastRecalculatedAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.ProjectId }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
