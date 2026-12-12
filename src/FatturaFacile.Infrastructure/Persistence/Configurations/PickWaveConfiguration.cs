// <copyright file="PickWaveConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="PickWave"/> to "pick_waves".
/// </summary>
public sealed class PickWaveConfiguration : IEntityTypeConfiguration<PickWave>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<PickWave> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("pick_waves");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.WarehouseId).IsRequired();
        _ = builder.Property(e => e.WaveNumber).HasMaxLength(100).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.StagingBinId).IsRequired();
        _ = builder.Property(e => e.AssignedPickerUserId);
        _ = builder.Property(e => e.Notes).HasMaxLength(PickWave.NotesMaxLength);
        _ = builder.Property(e => e.Shortages);
        _ = builder.Property(e => e.ReleasedAt);
        _ = builder.Property(e => e.CompletedAt);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Warehouse>().WithMany().HasForeignKey(e => e.WarehouseId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasOne<WarehouseBin>().WithMany().HasForeignKey(e => e.StagingBinId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(e => new { e.TenantId, e.WaveNumber });
        _ = builder.HasIndex(e => new { e.WarehouseId, e.Status });
        _ = builder.HasIndex(e => e.CompanyId);
    }
}
