// <copyright file="QmcConditionRuleConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.QualityMaintenance;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="QmcConditionRule"/>.</summary>
public sealed class QmcConditionRuleConfiguration : IEntityTypeConfiguration<QmcConditionRule>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<QmcConditionRule> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("qmc_condition_rules");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.AssetId);
        _ = builder.Property(e => e.Name).HasMaxLength(200).IsRequired();
        _ = builder.Property(e => e.ParameterCode).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.Unit).HasMaxLength(20);
        _ = builder.Property(e => e.Direction).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.WarningThreshold).HasPrecision(18, 6);
        _ = builder.Property(e => e.CriticalThreshold).HasPrecision(18, 6);
        _ = builder.Property(e => e.PlanId);
        _ = builder.Property(e => e.AutoWorkOrder);
        _ = builder.Property(e => e.CooldownHours);
        _ = builder.Property(e => e.IsActive);
        _ = builder.Property(e => e.LastTriggeredAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.AssetId });
    }
}
