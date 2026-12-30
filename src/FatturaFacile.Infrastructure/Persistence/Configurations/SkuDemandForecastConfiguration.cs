// <copyright file="SkuDemandForecastConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Forecasting;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="SkuDemandForecast"/>.</summary>
public sealed class SkuDemandForecastConfiguration : IEntityTypeConfiguration<SkuDemandForecast>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SkuDemandForecast> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        _ = builder.ToTable("sku_demand_forecasts");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ProductId);
        _ = builder.Property(e => e.WarehouseId);
        _ = builder.Property(e => e.ForecastPeriodStart);
        _ = builder.Property(e => e.ForecastPeriodEnd);
        _ = builder.Property(e => e.PredictedDemandQty).HasPrecision(18, 4);
        _ = builder.Property(e => e.ConfidenceLowerBound).HasPrecision(18, 4);
        _ = builder.Property(e => e.ConfidenceUpperBound).HasPrecision(18, 4);
        _ = builder.Property(e => e.RecommendedReorderPoint).HasPrecision(18, 4);
        _ = builder.Property(e => e.RecommendedSafetyStock).HasPrecision(18, 4);
        _ = builder.Property(e => e.SeasonalityIndex).HasPrecision(10, 4);
        _ = builder.Property(e => e.SupplierLeadTimeAvgDays).HasPrecision(10, 2);
        _ = builder.Property(e => e.SupplierLeadTimeStdDevDays).HasPrecision(10, 2);
        _ = builder.Property(e => e.Model).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.AppliedToWmsAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.ProductId, e.WarehouseId, e.ForecastPeriodStart });

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
