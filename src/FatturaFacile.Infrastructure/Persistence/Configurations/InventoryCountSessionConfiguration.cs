// <copyright file="InventoryCountSessionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="InventoryCountSession"/> to "inventory_count_sessions".
/// </summary>
public sealed class InventoryCountSessionConfiguration : IEntityTypeConfiguration<InventoryCountSession>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<InventoryCountSession> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("inventory_count_sessions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(s => s.TenantId);
        _ = builder.Property(s => s.CompanyId);
        _ = builder.Property(s => s.WarehouseId).IsRequired();
        _ = builder.Property(s => s.WarehouseZoneId);
        _ = builder.Property(s => s.SessionNumber).HasMaxLength(InventoryCountSession.NumberMaxLength).IsRequired();
        _ = builder.Property(s => s.CountType).HasMaxLength(50).IsRequired();
        _ = builder.Property(s => s.Status).HasMaxLength(50).IsRequired();
        _ = builder.Property(s => s.ScheduledDate);
        _ = builder.Property(s => s.EffectiveAt);
        _ = builder.Property(s => s.SnapshotAt);
        _ = builder.Property(s => s.CompletedAt);
        _ = builder.Property(s => s.IsLocked);
        _ = builder.Property(s => s.IsBlind);
        _ = builder.Property(s => s.FreezesStock);
        _ = builder.Property(s => s.FreezeScope).HasMaxLength(20);
        _ = builder.Property(s => s.FrozenAt);
        _ = builder.Property(s => s.AssignedTo);
        _ = builder.Property(s => s.CycleCountPlanId);
        _ = builder.Property(s => s.InventoryAdjustmentId);
        _ = builder.Property(s => s.ApprovalMode).HasMaxLength(20);
        _ = builder.Property(s => s.ApprovalLevelRequired);
        _ = builder.Property(s => s.ApprovedBy);
        _ = builder.Property(s => s.ApprovedAt);
        _ = builder.Property(s => s.Notes).HasMaxLength(InventoryCountSession.NotesMaxLength);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(s => s.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Warehouse>().WithMany().HasForeignKey(s => s.WarehouseId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasOne<WarehouseZone>().WithMany().HasForeignKey(s => s.WarehouseZoneId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(s => new { s.TenantId, s.SessionNumber });
        _ = builder.HasIndex(s => new { s.WarehouseId, s.Status });
    }
}
