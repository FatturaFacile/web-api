// <copyright file="BudgetSpendCheckConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="BudgetSpendCheck"/> to the Laravel table "budget_spend_checks".</summary>
public sealed class BudgetSpendCheckConfiguration : IEntityTypeConfiguration<BudgetSpendCheck>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<BudgetSpendCheck> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("budget_spend_checks");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.SourceType).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.SourceId);
        _ = builder.Property(e => e.SourceNumber).HasMaxLength(255);
        _ = builder.Property(e => e.Stage).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.Outcome).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.RuleId);
        _ = builder.Property(e => e.OverrideId);
        _ = builder.Property(e => e.AccountId);
        _ = builder.Property(e => e.CostCenterId);
        _ = builder.Property(e => e.ProjectId);
        _ = builder.Property(e => e.FiscalYear);
        _ = builder.Property(e => e.BudgetAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.ActualAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.CommittedAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.RequestedAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.AvailableAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.ProjectedPercent).HasPrecision(18, 2);
        _ = builder.Property(e => e.UserId);
        _ = builder.Property(e => e.Message).HasMaxLength(500);
        _ = builder.HasIndex(e => new { e.TenantId, e.SourceType, e.SourceId });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
