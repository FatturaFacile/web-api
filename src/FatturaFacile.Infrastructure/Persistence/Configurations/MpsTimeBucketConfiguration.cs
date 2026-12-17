// <copyright file="MpsTimeBucketConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.MasterSchedule;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="MpsTimeBucket"/>.</summary>
public sealed class MpsTimeBucketConfiguration : IEntityTypeConfiguration<MpsTimeBucket>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<MpsTimeBucket> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("mps_time_buckets");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ScheduleId).HasColumnName("mps_item_schedule_id");
        _ = builder.Property(e => e.HorizonId).HasColumnName("mps_planning_horizon_id");
        _ = builder.Property(e => e.BucketIndex);
        _ = builder.Property(e => e.PeriodStart);
        _ = builder.Property(e => e.PeriodEnd);
        _ = builder.Property(e => e.WorkingDaysCount);
        _ = builder.Property(e => e.TimeFenceZone).HasMaxLength(16).IsRequired();
        _ = builder.Property(e => e.IsFrozen);
        _ = builder.Property(e => e.IsManuallyLocked);
        _ = builder.Property(e => e.ForecastDemandQty).HasPrecision(18, 4);
        _ = builder.Property(e => e.ForecastIsManual);
        _ = builder.Property(e => e.FirmSalesOrderQty).HasPrecision(18, 4);
        _ = builder.Property(e => e.ConsumedForecastQty).HasPrecision(18, 4);
        _ = builder.Property(e => e.NetDemandQty).HasPrecision(18, 4);
        _ = builder.Property(e => e.SuggestedMpsReceiptQty).HasPrecision(18, 4);
        _ = builder.Property(e => e.ConfirmedMpsReceiptQty).HasPrecision(18, 4);
        _ = builder.Property(e => e.ConfirmedIsManual);
        _ = builder.Property(e => e.ProjectedAvailableBalancePab).HasPrecision(18, 4);
        _ = builder.Property(e => e.AvailableToPromiseAtp).HasPrecision(18, 4);
        _ = builder.Property(e => e.OverrideReason).HasMaxLength(1000);
        _ = builder.Property(e => e.ReleasedAt);
        _ = builder.HasIndex(e => new { e.ScheduleId, e.PeriodStart });
        _ = builder.HasIndex(e => new { e.TenantId, e.HorizonId });
    }
}
