// <copyright file="BudgetOverrideConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="BudgetOverride"/> to the Laravel table "budget_overrides".</summary>
public sealed class BudgetOverrideConfiguration : IEntityTypeConfiguration<BudgetOverride>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<BudgetOverride> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("budget_overrides");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Scope).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.SourceType).HasMaxLength(20);
        _ = builder.Property(e => e.SourceId);
        _ = builder.Property(e => e.SourceNumber).HasMaxLength(60);
        _ = builder.Property(e => e.AccountId);
        _ = builder.Property(e => e.CostCenterId);
        _ = builder.Property(e => e.ProjectId);
        _ = builder.Property(e => e.FiscalYear);
        _ = builder.Property(e => e.RequestedAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.ShortfallAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.ApprovedAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.ConsumedAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.Reason).HasMaxLength(2000).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.RequestedBy);
        _ = builder.Property(e => e.DecidedBy);
        _ = builder.Property(e => e.DecidedAt);
        _ = builder.Property(e => e.DecisionComment).HasMaxLength(1000);
        _ = builder.Property(e => e.ValidUntil);
        _ = builder.Property(e => e.LockVersion).IsConcurrencyToken();
        _ = builder.Ignore(e => e.RemainingAmount);
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
