// <copyright file="ScannerDeviceConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Wms;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="ScannerDevice"/> to "wms_scanner_devices".
/// </summary>
public sealed class ScannerDeviceConfiguration : IEntityTypeConfiguration<ScannerDevice>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<ScannerDevice> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("wms_scanner_devices");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.DeviceUid).HasMaxLength(ScannerDevice.DeviceUidMaxLength).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(ScannerDevice.NameMaxLength).IsRequired();
        _ = builder.Property(e => e.VendorDriver).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Model).HasMaxLength(ScannerDevice.ModelMaxLength);
        _ = builder.Property(e => e.OsVersion).HasMaxLength(ScannerDevice.VersionMaxLength);
        _ = builder.Property(e => e.AppVersion).HasMaxLength(ScannerDevice.VersionMaxLength);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.WarehouseId);
        _ = builder.Property(e => e.WarehouseZoneId);
        _ = builder.Property(e => e.ProfileId);
        _ = builder.Property(e => e.AssignedUserId);
        _ = builder.Property(e => e.BatteryLevel);
        _ = builder.Property(e => e.IsCharging);
        _ = builder.Property(e => e.Connectivity).HasMaxLength(20);
        _ = builder.Property(e => e.LastIp).HasMaxLength(ScannerDevice.IpMaxLength);
        _ = builder.Property(e => e.RegisteredAt);
        _ = builder.Property(e => e.LastHeartbeatAt);
        _ = builder.Property(e => e.TelemetryJson).HasColumnName("telemetry");
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Warehouse>().WithMany().HasForeignKey(e => e.WarehouseId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<ScannerProfile>().WithMany().HasForeignKey(e => e.ProfileId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(e => new { e.TenantId, e.DeviceUid });
        _ = builder.HasIndex(e => new { e.TenantId, e.WarehouseId, e.Status });
        _ = builder.HasIndex(e => new { e.TenantId, e.AssignedUserId });
        _ = builder.HasIndex(e => e.CompanyId);
    }
}
