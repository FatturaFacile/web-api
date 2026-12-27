// <copyright file="AlertRuleConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Observability;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="AlertRule"/> to "observability_alert_rules".</summary>
public sealed class AlertRuleConfiguration : IEntityTypeConfiguration<AlertRule>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AlertRule> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("observability_alert_rules");
        _ = builder.HasKey(e => e.Id);
        _ = builder.Property(e => e.Id).ValueGeneratedNever();
        _ = builder.Property(e => e.Name).HasMaxLength(160).IsRequired();
        _ = builder.Property(e => e.Metric).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Component).HasMaxLength(40);
        _ = builder.Property(e => e.Operator).HasMaxLength(4).IsRequired();
        _ = builder.Property(e => e.Severity).HasMaxLength(12).IsRequired();
        _ = builder.HasIndex(e => new { e.TenantId, e.Enabled }).HasDatabaseName("obs_rule_tenant_enabled_idx");
    }
}
