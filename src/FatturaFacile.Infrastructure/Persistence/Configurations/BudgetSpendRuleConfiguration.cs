// <copyright file="BudgetSpendRuleConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Budgeting;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="BudgetSpendRule"/> to the Laravel table "budget_spend_rules".</summary>
public sealed class BudgetSpendRuleConfiguration : IEntityTypeConfiguration<BudgetSpendRule>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<BudgetSpendRule> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("budget_spend_rules");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Name).HasMaxLength(160).IsRequired();
        _ = builder.Property(e => e.AccountId);
        _ = builder.Property(e => e.CostCenterId);
        _ = builder.Property(e => e.ProjectId);
        _ = builder.Property(e => e.Mode).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.ThresholdPercent).HasPrecision(7, 2);
        _ = builder.Property(e => e.DocumentTypes).HasMaxLength(100).IsRequired();
        _ = builder.Property(e => e.Stages).HasMaxLength(100).IsRequired();
        _ = builder.Property(e => e.EnforceWithoutBudget);
        _ = builder.Property(e => e.Priority);
        _ = builder.Property(e => e.IsActive);
        _ = builder.HasIndex(e => new { e.TenantId, e.IsActive });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
