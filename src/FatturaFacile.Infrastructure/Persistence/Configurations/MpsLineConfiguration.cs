// <copyright file="MpsLineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.MasterSchedule;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="MpsLine"/>.</summary>
public sealed class MpsLineConfiguration : IEntityTypeConfiguration<MpsLine>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<MpsLine> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("mps_lines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.MfgItemId);
        _ = builder.Property(e => e.DueDate);
        _ = builder.Property(e => e.Quantity).HasPrecision(18, 4);
        _ = builder.Property(e => e.HorizonId).HasColumnName("mps_planning_horizon_id");
        _ = builder.Property(e => e.ScheduleId).HasColumnName("mps_item_schedule_id");
        _ = builder.Property(e => e.BucketId).HasColumnName("mps_time_bucket_id");
        _ = builder.Property(e => e.ReleasedAt);
        _ = builder.HasIndex(e => e.BucketId).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.DueDate });
    }
}
