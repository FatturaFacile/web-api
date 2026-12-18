// <copyright file="AttClockDetailConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Attendance;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="AttClockDetail"/>.</summary>
public sealed class AttClockDetailConfiguration : IEntityTypeConfiguration<AttClockDetail>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AttClockDetail> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("att_clock_details");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ClockEventId);
        _ = builder.Property(e => e.UserId);
        _ = builder.Property(e => e.WorkDate);
        _ = builder.Property(e => e.WorkMode).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Channel).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.SiteId);
        _ = builder.Property(e => e.IsWithinGeofence);
        _ = builder.Property(e => e.WifiSsidMatched);
        _ = builder.Property(e => e.DistanceMeters);
        _ = builder.Property(e => e.AccuracyMeters);
        _ = builder.Property(e => e.BadgeOrDeviceIdentifier).HasMaxLength(120);
        _ = builder.Property(e => e.PayloadHash).HasMaxLength(64).IsRequired();
        _ = builder.Property(e => e.IpAddress).HasMaxLength(45);
        _ = builder.Property(e => e.DeviceInfo).HasMaxLength(255);
        _ = builder.Property(e => e.IsManualCorrection);
        _ = builder.Property(e => e.CorrectionRequestId);
        _ = builder.Property(e => e.AnomalyReason).HasMaxLength(60);
        _ = builder.HasIndex(e => new { e.TenantId, e.PayloadHash }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.ClockEventId });
        _ = builder.HasIndex(e => new { e.TenantId, e.UserId, e.WorkDate });
    }
}
