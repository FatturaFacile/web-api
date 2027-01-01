// <copyright file="CrmSalesForecastConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CrmSalesForecast"/> to "crm_sales_forecasts".</summary>
public sealed class CrmSalesForecastConfiguration : IEntityTypeConfiguration<CrmSalesForecast>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CrmSalesForecast> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("crm_sales_forecasts");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Period).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.PipelineAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.BestCaseAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.CommitAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.ClosedAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.WeightedAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.QuotaAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.AttainmentPercent).HasPrecision(9, 2);
        _ = builder.HasIndex(e => new { e.TenantId, e.Period, e.UserId });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
