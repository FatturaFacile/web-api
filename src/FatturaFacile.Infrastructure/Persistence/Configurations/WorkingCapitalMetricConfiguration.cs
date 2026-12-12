// <copyright file="WorkingCapitalMetricConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Treasury;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="WorkingCapitalMetric"/> to the Laravel table "working_capital_metrics": one per tenant and day.
/// </summary>
public sealed class WorkingCapitalMetricConfiguration : IEntityTypeConfiguration<WorkingCapitalMetric>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<WorkingCapitalMetric> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("working_capital_metrics");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.MetricDate).IsRequired();
        _ = builder.Property(e => e.AccountsReceivableTotal).HasPrecision(15, 2);
        _ = builder.Property(e => e.AccountsPayableTotal).HasPrecision(15, 2);
        _ = builder.Property(e => e.InventoryValuationTotal).HasPrecision(15, 2);
        _ = builder.Property(e => e.Trailing12MRevenue).HasPrecision(15, 2);
        _ = builder.Property(e => e.Trailing12MCogs).HasPrecision(15, 2);
        _ = builder.Property(e => e.DsoDays).HasPrecision(8, 2);
        _ = builder.Property(e => e.DpoDays).HasPrecision(8, 2);
        _ = builder.Property(e => e.DioDays).HasPrecision(8, 2);
        _ = builder.Property(e => e.CashConversionCycleDays).HasPrecision(8, 2);
        _ = builder.Property(e => e.CurrentRatio).HasPrecision(6, 3);
        _ = builder.Property(e => e.QuickRatio).HasPrecision(6, 3);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.MetricDate }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
