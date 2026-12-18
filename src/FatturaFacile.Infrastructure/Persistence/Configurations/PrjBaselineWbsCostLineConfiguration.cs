// <copyright file="PrjBaselineWbsCostLineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PrjBaselineWbsCostLine"/>.</summary>
public sealed class PrjBaselineWbsCostLineConfiguration : IEntityTypeConfiguration<PrjBaselineWbsCostLine>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PrjBaselineWbsCostLine> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("prj_baseline_wbs_cost_lines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.BaselineBudgetId);
        _ = builder.Property(e => e.WbsNodeId);
        _ = builder.Property(e => e.CostCategory).HasMaxLength(64).IsRequired();
        _ = builder.Property(e => e.BudgetedQty).HasPrecision(18, 4);
        _ = builder.Property(e => e.BudgetedUnitCost).HasPrecision(18, 4);
        _ = builder.Property(e => e.TotalBaselineCost).HasPrecision(18, 4);
        _ = builder.Property(e => e.ApprovedVariations).HasPrecision(18, 4);
        _ = builder.Property(e => e.RevisedBudget).HasPrecision(18, 4);
        _ = builder.Property(e => e.ManualEtcOverride).HasPrecision(18, 4);
        _ = builder.HasIndex(e => new { e.TenantId, e.BaselineBudgetId, e.WbsNodeId, e.CostCategory }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
