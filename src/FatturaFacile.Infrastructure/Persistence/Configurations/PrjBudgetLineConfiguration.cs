// <copyright file="PrjBudgetLineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PrjBudgetLine"/>.</summary>
public sealed class PrjBudgetLineConfiguration : IEntityTypeConfiguration<PrjBudgetLine>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PrjBudgetLine> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("prj_budget_lines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.BudgetId);
        _ = builder.Property(e => e.PhaseId);
        _ = builder.Property(e => e.CostCategory).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Description).HasMaxLength(300).IsRequired();
        _ = builder.Property(e => e.PlannedQuantity).HasPrecision(18, 4);
        _ = builder.Property(e => e.PlannedUnitCost).HasPrecision(18, 4);
        _ = builder.Property(e => e.PlannedTotalCost).HasPrecision(18, 2);
        _ = builder.Property(e => e.PlannedRevenueAmount).HasPrecision(18, 2);
        _ = builder.HasIndex(e => new { e.TenantId, e.BudgetId });
    }
}
