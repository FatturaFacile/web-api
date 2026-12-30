// <copyright file="BulkDataQualityRuleConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.BulkOperations;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="BulkDataQualityRule"/>.</summary>
public sealed class BulkDataQualityRuleConfiguration : IEntityTypeConfiguration<BulkDataQualityRule>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<BulkDataQualityRule> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        _ = builder.ToTable("bulk_data_quality_rules");
        _ = builder.HasKey(e => e.Id);
        _ = builder.Property(e => e.Id).ValueGeneratedNever();
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.EntityType).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.RuleType).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.RuleCode).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.Severity).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.ConfigJson);
        _ = builder.HasIndex(e => new { e.TenantId, e.EntityType, e.RuleType, e.RuleCode }).IsUnique();

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
