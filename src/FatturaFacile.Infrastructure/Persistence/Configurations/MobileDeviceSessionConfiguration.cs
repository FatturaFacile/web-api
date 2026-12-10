// <copyright file="MobileDeviceSessionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Mobile;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps the devices of the mobile app (table "mobile_device_sessions").
/// </summary>
public sealed class MobileDeviceSessionConfiguration : IEntityTypeConfiguration<MobileDeviceSession>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<MobileDeviceSession> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("mobile_device_sessions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.UserId);
        _ = builder.Property(e => e.DeviceId).HasMaxLength(MobileDeviceSession.DeviceTextMaxLength).IsRequired();
        _ = builder.Property(e => e.DeviceName).HasMaxLength(MobileDeviceSession.DeviceTextMaxLength);
        _ = builder.Property(e => e.Platform).HasMaxLength(32).IsRequired();
        _ = builder.Property(e => e.PushProvider).HasMaxLength(16);
        _ = builder.Property(e => e.PushToken);
        _ = builder.Property(e => e.AppVersion).HasMaxLength(MobileDeviceSession.AppVersionMaxLength);
        _ = builder.Property(e => e.BiometricEnrolled);
        _ = builder.Property(e => e.PushApprovalEnabled);
        _ = builder.Property(e => e.UserSessionId);
        _ = builder.Property(e => e.LastActiveAt);
        _ = builder.Property(e => e.IsRevoked);
        _ = builder.Property(e => e.RevokedAt);
        _ = builder.Property(e => e.RevokeReason).HasMaxLength(64);
        _ = builder.Property(e => e.WipeRequestedAt);
        _ = builder.Property(e => e.WipeAcknowledgedAt);
        _ = builder.Ignore(e => e.NeedsWipe);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.UserId, e.DeviceId }).HasDatabaseName("mds_user_device_idx");
        _ = builder.HasIndex(e => e.UserSessionId).HasDatabaseName("mds_session_idx");
    }
}
