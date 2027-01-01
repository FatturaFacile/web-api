// <copyright file="CrmLeadScoringRuleConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CrmLeadScoringRule"/> to "crm_lead_scoring_rules".</summary>
public sealed class CrmLeadScoringRuleConfiguration : IEntityTypeConfiguration<CrmLeadScoringRule>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CrmLeadScoringRule> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("crm_lead_scoring_rules");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Code).HasMaxLength(50);
        _ = builder.Property(e => e.Name).HasMaxLength(150).IsRequired();
        _ = builder.Property(e => e.Category).HasMaxLength(20);
        _ = builder.Property(e => e.RuleType).HasMaxLength(20);
        _ = builder.Property(e => e.Field).HasMaxLength(100);
        _ = builder.Property(e => e.EventType).HasMaxLength(30);
        _ = builder.Property(e => e.Operator).HasMaxLength(30);
        _ = builder.Property(e => e.Value).HasMaxLength(2000);
        _ = builder.Property(e => e.ActivityType).HasMaxLength(30);
        _ = builder.Property(e => e.ActivityStatus).HasMaxLength(30);
        _ = builder.HasIndex(e => new { e.TenantId, e.Code }).IsUnique().HasFilter("code IS NOT NULL AND deleted_at IS NULL");
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
