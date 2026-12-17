// <copyright file="MpsItemScheduleConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.MasterSchedule;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="MpsItemSchedule"/>.</summary>
public sealed class MpsItemScheduleConfiguration : IEntityTypeConfiguration<MpsItemSchedule>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<MpsItemSchedule> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("mps_item_schedules");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.HorizonId).HasColumnName("mps_planning_horizon_id");
        _ = builder.Property(e => e.MfgItemId);
        _ = builder.Property(e => e.ProductId);
        _ = builder.Property(e => e.WarehouseId);
        _ = builder.Property(e => e.LotSizingPolicy).HasMaxLength(32).IsRequired();
        _ = builder.Property(e => e.FixedOrderQty).HasPrecision(18, 4);
        _ = builder.Property(e => e.EoqQty).HasPrecision(18, 4);
        _ = builder.Property(e => e.PeriodOrderBuckets);
        _ = builder.Property(e => e.MinimumOrderQty).HasPrecision(18, 4);
        _ = builder.Property(e => e.OrderMultipleQty).HasPrecision(18, 4);
        _ = builder.Property(e => e.LeadTimeDays);
        _ = builder.Property(e => e.SafetyStockQty).HasPrecision(18, 4);
        _ = builder.Property(e => e.InitialOnHandQty).HasPrecision(18, 4);
        _ = builder.Property(e => e.NetDemandConsumptionRule).HasMaxLength(48);
        _ = builder.Property(e => e.SalesQuotaSharePct).HasPrecision(7, 4);
        _ = builder.Property(e => e.Status).HasMaxLength(24).IsRequired();
        _ = builder.HasIndex(e => new { e.TenantId, e.HorizonId, e.MfgItemId });
    }
}
