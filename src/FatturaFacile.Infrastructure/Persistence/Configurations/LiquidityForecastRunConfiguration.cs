// <copyright file="LiquidityForecastRunConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Forecasting;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="LiquidityForecastRun"/>.</summary>
public sealed class LiquidityForecastRunConfiguration : IEntityTypeConfiguration<LiquidityForecastRun>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<LiquidityForecastRun> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        _ = builder.ToTable("ai_liquidity_forecast_runs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.GeneratedAt);
        _ = builder.Property(e => e.HorizonDays);
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.StartingCashBalance).HasPrecision(18, 2);
        _ = builder.Property(e => e.DailyProjectionsJson).IsRequired();
        _ = builder.Property(e => e.KeyDriversJson).IsRequired();
        _ = builder.Property(e => e.WhatIfParametersJson);
        _ = builder.HasIndex(e => new { e.TenantId, e.HorizonDays, e.GeneratedAt });

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
