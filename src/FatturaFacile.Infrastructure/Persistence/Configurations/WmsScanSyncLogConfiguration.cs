// <copyright file="WmsScanSyncLogConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Wms;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps the offline scan ledger.
/// </summary>
public sealed class WmsScanSyncLogConfiguration : IEntityTypeConfiguration<WmsScanSyncLog>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<WmsScanSyncLog> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("wms_scan_sync_logs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.DeviceId);
        _ = builder.Property(e => e.DeviceUid).HasMaxLength(80).IsRequired();
        _ = builder.Property(e => e.UserId);
        _ = builder.Property(e => e.ClientEventUuid).HasMaxLength(64).IsRequired();
        _ = builder.Property(e => e.SequenceNumber);
        _ = builder.Property(e => e.Workflow).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Operation).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.SubjectKey).HasMaxLength(160);
        _ = builder.Property(e => e.Payload).IsRequired();
        _ = builder.Property(e => e.ScannedAt);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Result);
        _ = builder.Property(e => e.ConflictCode).HasMaxLength(100);
        _ = builder.Property(e => e.ConflictMessage).HasMaxLength(500);
        _ = builder.Property(e => e.ProcessedAt);
        _ = builder.Property(e => e.ResolvedAt);
        _ = builder.Property(e => e.ResolvedBy);
        _ = builder.Property(e => e.Resolution).HasMaxLength(20);
        _ = builder.Property(e => e.ResolutionNote).HasMaxLength(500);
        _ = builder.Property(e => e.AutoResolutionPolicy).HasMaxLength(30);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.ClientEventUuid }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.SubjectKey });
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
        _ = builder.HasIndex(e => e.CompanyId);
    }
}
