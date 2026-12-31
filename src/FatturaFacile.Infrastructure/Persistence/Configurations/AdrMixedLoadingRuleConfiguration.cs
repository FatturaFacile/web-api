// <copyright file="AdrMixedLoadingRuleConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DangerousGoods;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="AdrMixedLoadingRule"/>.</summary>
public sealed class AdrMixedLoadingRuleConfiguration : IEntityTypeConfiguration<AdrMixedLoadingRule>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AdrMixedLoadingRule> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("adr_mixed_loading_rules");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ClassA).HasMaxLength(4).IsRequired();
        _ = builder.Property(e => e.ClassB).HasMaxLength(4).IsRequired();
        _ = builder.Property(e => e.Rule).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.ReasonCode).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.Source).HasMaxLength(30).IsRequired();
        _ = builder.HasIndex(e => new { e.TenantId, e.ClassA, e.ClassB });
    }
}
