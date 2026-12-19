// <copyright file="ExpensePolicyRuleConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ExpenseManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ExpensePolicyRule"/> to the exm_policy_rules table.</summary>
public sealed class ExpensePolicyRuleConfiguration : IEntityTypeConfiguration<ExpensePolicyRule>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ExpensePolicyRule> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("exm_policy_rules");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.PolicyId);
        _ = builder.Property(e => e.CategoryCode).HasMaxLength(60);
        _ = builder.Property(e => e.RuleType).HasMaxLength(30);
        _ = builder.Property(e => e.LimitAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.Severity).HasMaxLength(20);
        _ = builder.HasIndex(e => e.PolicyId);
    }
}
