// <copyright file="LiquiditySettingsConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.LiquidityPlanning;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="LiquiditySettings"/> to the Laravel table "lp_settings".</summary>
public sealed class LiquiditySettingsConfiguration : IEntityTypeConfiguration<LiquiditySettings>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<LiquiditySettings> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("lp_settings");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Jurisdiction).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.ShareCapital).HasPrecision(15, 2);
        _ = builder.Property(e => e.LegalMinimumCapital).HasPrecision(15, 2);
        _ = builder.Property(e => e.MinimumLiquidity).HasPrecision(15, 2);
        _ = builder.Property(e => e.DscrCriticalThreshold).HasPrecision(8, 2);
        _ = builder.Property(e => e.DscrWarningThreshold).HasPrecision(8, 2);
        _ = builder.Property(e => e.MaxPfnEbitda).HasPrecision(8, 2);
        _ = builder.Property(e => e.EbitdaOverride).HasPrecision(15, 2);
        _ = builder.Property(e => e.NetEquityOverride).HasPrecision(15, 2);
        _ = builder.Property(e => e.AlertCooldownHours);
        _ = builder.Property(e => e.NotifyEmailsJson);
        _ = builder.Property(e => e.EmailAlertsEnabled);
        _ = builder.Property(e => e.CollectionBehaviorDays);
        _ = builder.Property(e => e.PayrollMonthlyOverride).HasPrecision(15, 2);
        _ = builder.Property(e => e.PayrollPayDay);
        _ = builder.Property(e => e.TaxMonthlyEstimate).HasPrecision(15, 2);
        _ = builder.HasIndex(e => e.TenantId);
    }
}
