// <copyright file="PrjBaselineBudgetConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PrjBaselineBudget"/>.</summary>
public sealed class PrjBaselineBudgetConfiguration : IEntityTypeConfiguration<PrjBaselineBudget>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PrjBaselineBudget> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("prj_baseline_budgets");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.ProjectId);
        _ = builder.Property(e => e.VersionNumber);
        _ = builder.Property(e => e.ContractedRevenueAmount).HasPrecision(18, 4);
        _ = builder.Property(e => e.TargetGrossMarginPct).HasPrecision(8, 4);
        _ = builder.Property(e => e.TolerancePct).HasPrecision(8, 4);
        _ = builder.Property(e => e.WipMethod).HasMaxLength(64).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(32).IsRequired();
        _ = builder.Property(e => e.LockedAt);
        _ = builder.Property(e => e.AuthorUserId);
        _ = builder.HasIndex(e => new { e.TenantId, e.ProjectId, e.VersionNumber }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
