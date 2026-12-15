// <copyright file="PickingWaveConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Wms;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="PickingWave"/> to "picking_waves".
/// </summary>
public sealed class PickingWaveConfiguration : IEntityTypeConfiguration<PickingWave>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<PickingWave> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("picking_waves");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.WarehouseId);
        _ = builder.Property(e => e.RuleId);
        _ = builder.Property(e => e.WaveNumber).HasMaxLength(PickingWave.NumberMaxLength).IsRequired();
        _ = builder.Property(e => e.Strategy).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.CartId);
        _ = builder.Property(e => e.StagingBinId);
        _ = builder.Property(e => e.CutoffAt);
        _ = builder.Property(e => e.PlannedStartAt);
        _ = builder.Property(e => e.ReleasedAt);
        _ = builder.Property(e => e.StartedAt);
        _ = builder.Property(e => e.CompletedAt);
        _ = builder.Property(e => e.TotalOrders);
        _ = builder.Property(e => e.TotalLines);
        _ = builder.Property(e => e.TotalUnits).HasPrecision(18, 4);
        _ = builder.Property(e => e.TotalWeightKg).HasPrecision(18, 3);
        _ = builder.Property(e => e.EstimatedWalkDistanceMeters).HasPrecision(18, 2);
        _ = builder.Property(e => e.BaselineWalkDistanceMeters).HasPrecision(18, 2);
        _ = builder.Property(e => e.DistanceSavedPercent).HasPrecision(7, 2);
        _ = builder.Property(e => e.AssignedUserId);
        _ = builder.Property(e => e.Notes).HasMaxLength(PickingWave.NotesMaxLength);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.CompanyId, e.WaveNumber }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.WarehouseId, e.Status });
        _ = builder.HasIndex(e => e.CompanyId);
    }
}
