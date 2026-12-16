// <copyright file="VlmDeviceConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Wms;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="VlmDevice"/> to the Laravel table "wms_vlm_devices". The gateway token and the callback secret are stored
/// protected by the application layer.
/// </summary>
public sealed class VlmDeviceConfiguration : IEntityTypeConfiguration<VlmDevice>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<VlmDevice> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("wms_vlm_devices");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.WarehouseId).IsRequired();
        _ = builder.Property(e => e.WarehouseZoneId);
        _ = builder.Property(e => e.Code).HasMaxLength(VlmDevice.CodeMaxLength).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(VlmDevice.NameMaxLength).IsRequired();
        _ = builder.Property(e => e.Vendor).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.EndpointUrl).HasMaxLength(VlmDevice.EndpointMaxLength);
        _ = builder.Property(e => e.AuthTokenProtected).HasColumnName("auth_token");
        _ = builder.Property(e => e.CallbackSecretProtected).HasColumnName("callback_secret");
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.IsActive);
        _ = builder.Property(e => e.SettingsJson).HasColumnName("settings");
        _ = builder.Property(e => e.LastSeenAt);
        _ = builder.Property(e => e.LastError);
        _ = builder.Property(e => e.Notes);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Warehouse>().WithMany().HasForeignKey(e => e.WarehouseId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<WarehouseZone>().WithMany().HasForeignKey(e => e.WarehouseZoneId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(e => new { e.TenantId, e.WarehouseId, e.Code });
        _ = builder.HasIndex(e => new { e.TenantId, e.WarehouseZoneId, e.IsActive });
        _ = builder.HasIndex(e => e.CompanyId);
    }
}
