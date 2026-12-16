// <copyright file="ControllingBudgetPlanConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Controlling;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ControllingBudgetPlan"/> to the Laravel table "controlling_budget_plans".</summary>
public sealed class ControllingBudgetPlanConfiguration : IEntityTypeConfiguration<ControllingBudgetPlan>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ControllingBudgetPlan> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("controlling_budget_plans");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Code).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(160).IsRequired();
        _ = builder.Property(e => e.FiscalYear);
        _ = builder.Property(e => e.PlanType).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.VersionNumber);
        _ = builder.Property(e => e.ParentPlanId);
        _ = builder.Property(e => e.CutoffMonth);
        _ = builder.Property(e => e.Status).HasMaxLength(12).IsRequired();
        _ = builder.Property(e => e.CurrencyCode).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.ApprovedBy);
        _ = builder.Property(e => e.ApprovedAt);
        _ = builder.Property(e => e.Notes);
        _ = builder.HasIndex(e => new { e.TenantId, e.FiscalYear, e.PlanType });
        _ = builder.HasIndex(e => new { e.TenantId, e.Code }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => e.ParentPlanId);
    }
}
