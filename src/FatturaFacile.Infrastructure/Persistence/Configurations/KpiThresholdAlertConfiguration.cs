// <copyright file="KpiThresholdAlertConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.KpiDashboards;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="KpiThresholdAlert"/>.</summary>
public sealed class KpiThresholdAlertConfiguration : IEntityTypeConfiguration<KpiThresholdAlert>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<KpiThresholdAlert> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        _ = builder.ToTable("kpi_threshold_alert_logs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.RuleId);
        _ = builder.Property(e => e.ChannelsJson);
        _ = builder.Property(e => e.TriggeredAt);
        _ = builder.Property(e => e.CooldownUntil);
        _ = builder.Property(e => e.AcknowledgedAt);
        _ = builder.Property(e => e.AcknowledgedBy);
        _ = builder.Property(e => e.KpiCode).HasMaxLength(48).IsRequired();
        _ = builder.Property(e => e.Severity).HasMaxLength(12).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(16).IsRequired();
        _ = builder.Property(e => e.ObservedValue).HasPrecision(18, 4);
        _ = builder.Property(e => e.ThresholdValue).HasPrecision(18, 4);
        _ = builder.HasOne<KpiThresholdRule>().WithMany().HasForeignKey(e => e.RuleId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.KpiCode, e.Status });

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
