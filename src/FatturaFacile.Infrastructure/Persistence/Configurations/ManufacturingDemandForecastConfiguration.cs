// <copyright file="ManufacturingDemandForecastConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Manufacturing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ManufacturingDemandForecast"/>.</summary>
public sealed class ManufacturingDemandForecastConfiguration : IEntityTypeConfiguration<ManufacturingDemandForecast>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ManufacturingDemandForecast> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("mfg_demand_forecasts");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ItemId).HasColumnName("mfg_item_id");
        _ = builder.Property(e => e.ForecastDate);
        _ = builder.Property(e => e.Quantity).HasPrecision(15, 4);
        _ = builder.Property(e => e.Notes).HasMaxLength(1000);
        _ = builder.HasIndex(e => new { e.TenantId, e.ItemId, e.ForecastDate });
    }
}
