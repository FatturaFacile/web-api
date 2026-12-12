// <copyright file="WmsTaskConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Wms;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="WmsTask"/> to the Laravel table "wms_tasks".
/// </summary>
public sealed class WmsTaskConfiguration : IEntityTypeConfiguration<WmsTask>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<WmsTask> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("wms_tasks");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.LockVersion).IsConcurrencyToken();
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.WarehouseId).IsRequired();
        _ = builder.Property(e => e.TaskType).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Priority);
        _ = builder.Property(e => e.StockItemId);
        _ = builder.Property(e => e.SourceBinId);
        _ = builder.Property(e => e.DestinationBinId);
        _ = builder.Property(e => e.PlannedQuantity).HasPrecision(14, 4);
        _ = builder.Property(e => e.ConfirmedQuantity).HasPrecision(14, 4);
        _ = builder.Property(e => e.AssignedTo);
        _ = builder.Property(e => e.WaveId);
        _ = builder.Property(e => e.Reference).HasMaxLength(WmsTask.ReferenceMaxLength);
        _ = builder.Property(e => e.DueAt);
        _ = builder.Property(e => e.StartedAt);
        _ = builder.Property(e => e.CompletedAt);
        _ = builder.Property(e => e.ShortReason).HasMaxLength(255);
        _ = builder.Property(e => e.SkipReason).HasMaxLength(255);
        _ = builder.Property(e => e.SkipCount);
        _ = builder.Property(e => e.Notes);
        _ = builder.Property(e => e.StockPostingKey).HasMaxLength(100);
        _ = builder.Property(e => e.StockMovementId);
        _ = builder.Property(e => e.StockPostedAt);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Warehouse>().WithMany().HasForeignKey(e => e.WarehouseId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<StockItem>().WithMany().HasForeignKey(e => e.StockItemId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<WarehouseBin>().WithMany().HasForeignKey(e => e.SourceBinId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<WarehouseBin>().WithMany().HasForeignKey(e => e.DestinationBinId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<WmsWave>().WithMany().HasForeignKey(e => e.WaveId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(e => e.TaskType);
        _ = builder.HasIndex(e => e.Status);
        _ = builder.HasIndex(e => e.AssignedTo);
        _ = builder.HasIndex(e => e.StockPostingKey);
        _ = builder.HasIndex(e => e.StockMovementId);
        _ = builder.HasIndex(e => new { e.TenantId, e.WarehouseId, e.Status, e.Priority });
        _ = builder.HasIndex(e => new { e.TenantId, e.AssignedTo, e.Status });
        _ = builder.HasIndex(e => e.CompanyId);
    }
}
