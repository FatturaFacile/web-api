// <copyright file="CashForecastConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Treasury;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="CashForecast"/> to the Laravel table "cash_forecasts".
/// </summary>
public sealed class CashForecastConfiguration : IEntityTypeConfiguration<CashForecast>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CashForecast> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("cash_forecasts");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ForecastScenarioId).IsRequired();
        _ = builder.Property(e => e.ForecastNumber).HasMaxLength(CashForecast.NumberMaxLength).IsRequired();
        _ = builder.Property(e => e.CalculationDate).IsRequired();
        _ = builder.Property(e => e.HorizonDays);
        _ = builder.Property(e => e.OpeningCashBalance).HasPrecision(15, 2);
        _ = builder.Property(e => e.ProjectedInflows).HasPrecision(15, 2);
        _ = builder.Property(e => e.ProjectedOutflows).HasPrecision(15, 2);
        _ = builder.Property(e => e.ClosingCashBalance).HasPrecision(15, 2);
        _ = builder.Property(e => e.MinLiquidityThreshold).HasPrecision(15, 2);
        _ = builder.Property(e => e.DeficitDetected);
        _ = builder.Property(e => e.DeficitDate);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<ForecastScenario>().WithMany().HasForeignKey(e => e.ForecastScenarioId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(e => e.ForecastNumber);
        _ = builder.HasIndex(e => new { e.TenantId, e.CalculationDate });
    }
}
