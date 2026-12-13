// <copyright file="WmsScanEventConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Wms;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps scan events.
/// </summary>
public sealed class WmsScanEventConfiguration : IEntityTypeConfiguration<WmsScanEvent>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<WmsScanEvent> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("wms_scan_events");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.DeviceId);
        _ = builder.Property(e => e.WarehouseId);
        _ = builder.Property(e => e.UserId);
        _ = builder.Property(e => e.Workflow).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Step).HasMaxLength(30);
        _ = builder.Property(e => e.Operation).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.RawScan).HasMaxLength(1000).IsRequired();
        _ = builder.Property(e => e.Symbology).HasMaxLength(40);
        _ = builder.Property(e => e.ScanKind).HasMaxLength(20);
        _ = builder.Property(e => e.ResolvedType).HasMaxLength(20);
        _ = builder.Property(e => e.Parsed);
        _ = builder.Property(e => e.Signal).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.ErrorCode).HasMaxLength(100);
        _ = builder.Property(e => e.Message).HasMaxLength(500).IsRequired();
        _ = builder.Property(e => e.LatencyMs);
        _ = builder.Property(e => e.ClientEventUuid).HasMaxLength(64);
        _ = builder.Property(e => e.ScannedAt);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.ScannedAt });
        _ = builder.HasIndex(e => new { e.TenantId, e.Signal, e.ScannedAt });
        _ = builder.HasIndex(e => e.CompanyId);
    }
}
