// <copyright file="MpsOverrideLogConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.MasterSchedule;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="MpsOverrideLog"/>.</summary>
public sealed class MpsOverrideLogConfiguration : IEntityTypeConfiguration<MpsOverrideLog>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<MpsOverrideLog> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("mps_override_logs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.BucketId).HasColumnName("mps_time_bucket_id");
        _ = builder.Property(e => e.ScheduleId).HasColumnName("mps_item_schedule_id");
        _ = builder.Property(e => e.Field).HasMaxLength(48).IsRequired();
        _ = builder.Property(e => e.OldValue).HasPrecision(18, 4);
        _ = builder.Property(e => e.NewValue).HasPrecision(18, 4);
        _ = builder.Property(e => e.TimeFenceZone).HasMaxLength(16).IsRequired();
        _ = builder.Property(e => e.ManagementOverride);
        _ = builder.Property(e => e.Reason).HasMaxLength(1000);
        _ = builder.HasIndex(e => new { e.TenantId, e.BucketId });
    }
}
