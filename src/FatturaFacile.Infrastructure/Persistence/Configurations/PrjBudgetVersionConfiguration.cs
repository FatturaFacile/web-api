// <copyright file="PrjBudgetVersionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PrjBudgetVersion"/>.</summary>
public sealed class PrjBudgetVersionConfiguration : IEntityTypeConfiguration<PrjBudgetVersion>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PrjBudgetVersion> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("prj_budget_versions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.BudgetId);
        _ = builder.Property(e => e.VersionNumber);
        _ = builder.Property(e => e.RevisionReason).HasMaxLength(1000).IsRequired();
        _ = builder.Property(e => e.SnapshotPayload).IsRequired();
        _ = builder.Property(e => e.TotalRevenueBudget).HasPrecision(18, 2);
        _ = builder.Property(e => e.TotalCostBudget).HasPrecision(18, 2);
        _ = builder.Property(e => e.IsBaseline);
        _ = builder.Property(e => e.ApprovedBy);
        _ = builder.HasIndex(e => new { e.TenantId, e.BudgetId, e.VersionNumber }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
