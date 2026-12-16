// <copyright file="BudgetVersionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="BudgetVersion"/> to the Laravel table "budget_versions".</summary>
public sealed class BudgetVersionConfiguration : IEntityTypeConfiguration<BudgetVersion>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<BudgetVersion> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("budget_versions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Name).HasMaxLength(160).IsRequired();
        _ = builder.Property(e => e.Description).HasMaxLength(2000);
        _ = builder.Property(e => e.FiscalYear);
        _ = builder.Property(e => e.YearStart);
        _ = builder.Property(e => e.VersionType).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.ScenarioKind).HasMaxLength(30);
        _ = builder.Property(e => e.Granularity).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.RevisionNumber);
        _ = builder.Property(e => e.RevisionReason).HasMaxLength(1000);
        _ = builder.Property(e => e.RollingHorizonMonths);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.BaseVersionId);
        _ = builder.Property(e => e.ReforecastFromPeriod);
        _ = builder.Property(e => e.SeasonalWeightsJson).HasColumnName("seasonal_weights");
        _ = builder.Property(e => e.SubmittedBy);
        _ = builder.Property(e => e.SubmittedAt);
        _ = builder.Property(e => e.ApprovedBy);
        _ = builder.Property(e => e.ApprovedAt);
        _ = builder.Property(e => e.LockedBy);
        _ = builder.Property(e => e.LockedAt);
        _ = builder.Property(e => e.ApprovedBudgetYear);
        _ = builder.Property(e => e.LockVersion).IsConcurrencyToken();
        _ = builder.HasIndex(e => new { e.TenantId, e.FiscalYear });
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
        _ = builder.HasIndex(e => new { e.TenantId, e.ApprovedBudgetYear }).IsUnique();
        _ = builder.HasIndex(e => e.BaseVersionId);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
