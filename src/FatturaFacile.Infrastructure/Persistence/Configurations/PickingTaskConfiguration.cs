// <copyright file="PickingTaskConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Wms;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="PickingTask"/> to "picking_tasks".
/// </summary>
public sealed class PickingTaskConfiguration : IEntityTypeConfiguration<PickingTask>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<PickingTask> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("picking_tasks");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.PickingWaveId);
        _ = builder.Property(e => e.WarehouseId);
        _ = builder.Property(e => e.ZoneId);
        _ = builder.Property(e => e.HandoffSequence);
        _ = builder.Property(e => e.AssignedUserId);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.TotalLines);
        _ = builder.Property(e => e.EstimatedWalkDistanceMeters).HasPrecision(18, 2);
        _ = builder.Property(e => e.StartedAt);
        _ = builder.Property(e => e.CompletedAt);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<PickingWave>().WithMany().HasForeignKey(e => e.PickingWaveId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.PickingWaveId, e.HandoffSequence });
        _ = builder.HasIndex(e => new { e.TenantId, e.AssignedUserId, e.Status });
        _ = builder.HasIndex(e => e.CompanyId);
    }
}
