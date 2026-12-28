// <copyright file="KpiThresholdRuleConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.KpiDashboards;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="KpiThresholdRule"/>.</summary>
public sealed class KpiThresholdRuleConfiguration : IEntityTypeConfiguration<KpiThresholdRule>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<KpiThresholdRule> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        _ = builder.ToTable("kpi_threshold_rules");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.KpiCode).HasMaxLength(48).IsRequired();
        _ = builder.Property(e => e.Operator).HasMaxLength(4).IsRequired();
        _ = builder.Property(e => e.WarningValue).HasPrecision(18, 4);
        _ = builder.Property(e => e.CriticalValue).HasPrecision(18, 4);
        _ = builder.Property(e => e.ChannelsJson);
        _ = builder.Property(e => e.CooldownMinutes);
        _ = builder.Property(e => e.IsActive);
        _ = builder.HasIndex(e => new { e.TenantId, e.KpiCode });

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
