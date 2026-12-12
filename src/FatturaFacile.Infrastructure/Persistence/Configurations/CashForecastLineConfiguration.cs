// <copyright file="CashForecastLineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Treasury;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="CashForecastLine"/> to the Laravel table "cash_forecast_lines".
/// </summary>
public sealed class CashForecastLineConfiguration : IEntityTypeConfiguration<CashForecastLine>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CashForecastLine> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("cash_forecast_lines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CashForecastId).IsRequired();
        _ = builder.Property(e => e.ProjectedDate).IsRequired();
        _ = builder.Property(e => e.SourceCategory).HasMaxLength(CashForecastLine.CategoryMaxLength).IsRequired();
        _ = builder.Property(e => e.FlowType).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.ConfidenceWeight).HasPrecision(3, 2);
        _ = builder.Property(e => e.ExpectedAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.WeightedAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.SourceReference).HasMaxLength(CashForecastLine.ReferenceMaxLength);
        _ = builder.Property(e => e.SourceEntityId);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<CashForecast>().WithMany().HasForeignKey(e => e.CashForecastId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.ProjectedDate, e.FlowType });
    }
}
