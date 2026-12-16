// <copyright file="AnalyticalDerivationRuleConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AnalyticalAccounting;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="AnalyticalDerivationRule"/> to the Laravel table "analytical_derivation_rules".</summary>
public sealed class AnalyticalDerivationRuleConfiguration : IEntityTypeConfiguration<AnalyticalDerivationRule>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AnalyticalDerivationRule> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("analytical_derivation_rules");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Name).HasMaxLength(160).IsRequired();
        _ = builder.Property(e => e.Priority);
        _ = builder.Property(e => e.IsActive);
        _ = builder.Property(e => e.ValidFrom);
        _ = builder.Property(e => e.ValidTo);
        _ = builder.Property(e => e.AccountingCauseId);
        _ = builder.Property(e => e.JournalType).HasMaxLength(40);
        _ = builder.Property(e => e.ProductId);
        _ = builder.Property(e => e.ProductCategoryId);
        _ = builder.Property(e => e.AccountId);
        _ = builder.Property(e => e.CounterpartyType).HasMaxLength(20);
        _ = builder.Property(e => e.CounterpartyId);
        _ = builder.Property(e => e.CostCenterId);
        _ = builder.Property(e => e.ProfitCenterId);
        _ = builder.Property(e => e.ProjectId);
        _ = builder.Property(e => e.ProductLineId);
        _ = builder.Property(e => e.CostElementType).HasMaxLength(24);
        _ = builder.HasIndex(e => new { e.TenantId, e.IsActive, e.Priority });
    }
}
