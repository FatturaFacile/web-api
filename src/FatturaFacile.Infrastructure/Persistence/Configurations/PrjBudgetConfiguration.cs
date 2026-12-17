// <copyright file="PrjBudgetConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PrjBudget"/>.</summary>
public sealed class PrjBudgetConfiguration : IEntityTypeConfiguration<PrjBudget>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PrjBudget> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("prj_budgets");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.ProjectId);
        _ = builder.Property(e => e.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.CurrentVersionNumber);
        _ = builder.Property(e => e.TotalRevenueBudget).HasPrecision(18, 2);
        _ = builder.Property(e => e.TotalCostBudget).HasPrecision(18, 2);
        _ = builder.Property(e => e.LabourBudget).HasPrecision(18, 2);
        _ = builder.Property(e => e.MaterialBudget).HasPrecision(18, 2);
        _ = builder.Property(e => e.SupplierBudget).HasPrecision(18, 2);
        _ = builder.Property(e => e.FleetBudget).HasPrecision(18, 2);
        _ = builder.Property(e => e.ExpenseBudget).HasPrecision(18, 2);
        _ = builder.Property(e => e.ContingencyBudget).HasPrecision(18, 2);
        _ = builder.Property(e => e.ProjectedMarginAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.ProjectedMarginPercentage).HasPrecision(7, 2);
        _ = builder.Property(e => e.ApprovedBy);
        _ = builder.Property(e => e.ApprovedAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.ProjectId }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
