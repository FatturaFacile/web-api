// <copyright file="LiquidityAlertConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.LiquidityPlanning;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="LiquidityAlert"/> to the Laravel table "lp_alerts".</summary>
public sealed class LiquidityAlertConfiguration : IEntityTypeConfiguration<LiquidityAlert>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<LiquidityAlert> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("lp_alerts");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Type).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Severity).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Fingerprint).HasMaxLength(64).IsRequired();
        _ = builder.Property(e => e.TitleKey).HasMaxLength(120).IsRequired();
        _ = builder.Property(e => e.MessageKey).HasMaxLength(120).IsRequired();
        _ = builder.Property(e => e.ParamsJson);
        _ = builder.Property(e => e.DetectedAt);
        _ = builder.Property(e => e.AcknowledgedAt);
        _ = builder.Property(e => e.AcknowledgedBy);
        _ = builder.Property(e => e.ResolvedAt);
        _ = builder.Property(e => e.LastNotifiedAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.Status, e.DetectedAt });
        _ = builder.HasIndex(e => new { e.TenantId, e.Fingerprint });
    }
}
