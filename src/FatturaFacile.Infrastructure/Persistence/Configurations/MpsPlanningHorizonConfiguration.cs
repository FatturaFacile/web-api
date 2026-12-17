// <copyright file="MpsPlanningHorizonConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.MasterSchedule;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="MpsPlanningHorizon"/>.</summary>
public sealed class MpsPlanningHorizonConfiguration : IEntityTypeConfiguration<MpsPlanningHorizon>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<MpsPlanningHorizon> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("mps_planning_horizons");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Code).HasMaxLength(48).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(160).IsRequired();
        _ = builder.Property(e => e.IsActive);
        _ = builder.Property(e => e.HorizonStart);
        _ = builder.Property(e => e.HorizonEnd);
        _ = builder.Property(e => e.AnchorDate);
        _ = builder.Property(e => e.BucketGranularity).HasMaxLength(16).IsRequired();
        _ = builder.Property(e => e.FrozenTimeFenceDays);
        _ = builder.Property(e => e.SlushyTimeFenceDays);
        _ = builder.Property(e => e.LiquidTimeFenceDays);
        _ = builder.Property(e => e.NetDemandConsumptionRule).HasMaxLength(48).IsRequired();
        _ = builder.Property(e => e.ConsumptionBackwardBuckets);
        _ = builder.Property(e => e.ConsumptionForwardBuckets);
        _ = builder.Property(e => e.WorkingCalendarId);
        _ = builder.Property(e => e.LastImportAt);
        _ = builder.Property(e => e.LastRecalculatedAt);
        _ = builder.Property(e => e.ReleasedAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.Code }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
