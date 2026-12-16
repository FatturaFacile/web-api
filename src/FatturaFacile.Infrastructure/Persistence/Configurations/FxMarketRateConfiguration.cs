// <copyright file="FxMarketRateConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.FxHedging;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="FxMarketRate"/> to the Laravel table "fxh_market_rates".</summary>
public sealed class FxMarketRateConfiguration : IEntityTypeConfiguration<FxMarketRate>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<FxMarketRate> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("fxh_market_rates");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.RateDate);
        _ = builder.Property(e => e.BaseCurrency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.QuoteCurrency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.TenorDays);
        _ = builder.Property(e => e.Rate).HasPrecision(18, 8);
        _ = builder.Property(e => e.SwapPoints).HasPrecision(18, 8);
        _ = builder.Property(e => e.Source).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.IsManual);
        _ = builder.HasIndex(e => new { e.TenantId, e.BaseCurrency, e.QuoteCurrency, e.RateDate });
        _ = builder.HasIndex(e => new { e.RateDate, e.TenorDays });
    }
}
