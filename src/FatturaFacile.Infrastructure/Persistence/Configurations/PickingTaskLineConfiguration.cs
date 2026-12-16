// <copyright file="PickingTaskLineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Wms;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="PickingTaskLine"/> to "picking_task_lines".
/// </summary>
public sealed class PickingTaskLineConfiguration : IEntityTypeConfiguration<PickingTaskLine>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<PickingTaskLine> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("picking_task_lines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.PickingTaskId);
        _ = builder.Property(e => e.PickingWaveId);
        _ = builder.Property(e => e.SalesOrderId);
        _ = builder.Property(e => e.SalesOrderItemId);
        _ = builder.Property(e => e.ProductId);
        _ = builder.Property(e => e.StockItemId);
        _ = builder.Property(e => e.LotId);
        _ = builder.Property(e => e.SourceBinId);
        _ = builder.Property(e => e.TargetCartSlotId);
        _ = builder.Property(e => e.RouteSequence);
        _ = builder.Property(e => e.StepDistanceMeters).HasPrecision(18, 2);
        _ = builder.Property(e => e.QuantityRequested).HasPrecision(18, 4);
        _ = builder.Property(e => e.QuantityPicked).HasPrecision(18, 4);
        _ = builder.Property(e => e.QuantityShort).HasPrecision(18, 4);
        _ = builder.Property(e => e.ShortReason).HasMaxLength(30);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.PickedByUserId);
        _ = builder.Property(e => e.PickedAt);
        _ = builder.Property(e => e.AdjustmentReference).HasMaxLength(100);
        _ = builder.Property(e => e.StockMovementId);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<PickingTask>().WithMany().HasForeignKey(e => e.PickingTaskId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.PickingTaskId, e.RouteSequence });
        _ = builder.HasIndex(e => e.PickingWaveId);
        _ = builder.HasIndex(e => e.CompanyId);
    }
}
