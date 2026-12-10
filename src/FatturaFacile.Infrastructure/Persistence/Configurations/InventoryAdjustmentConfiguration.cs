// <copyright file="InventoryAdjustmentConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="InventoryAdjustment"/> to "inventory_adjustments".
/// </summary>
public sealed class InventoryAdjustmentConfiguration : IEntityTypeConfiguration<InventoryAdjustment>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<InventoryAdjustment> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("inventory_adjustments");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(a => a.TenantId);
        _ = builder.Property(a => a.CompanyId);
        _ = builder.Property(a => a.WarehouseId).IsRequired();
        _ = builder.Property(a => a.AdjustmentNumber).HasMaxLength(InventoryAdjustment.NumberMaxLength).IsRequired();
        _ = builder.Property(a => a.Reason).HasMaxLength(100).IsRequired();
        _ = builder.Property(a => a.Status).HasMaxLength(50).IsRequired();
        _ = builder.Property(a => a.NetValuationChange).HasPrecision(18, 2);
        _ = builder.Property(a => a.IsLocked);
        _ = builder.Property(a => a.CreatedByUserId);
        _ = builder.Property(a => a.ApprovedBy);
        _ = builder.Property(a => a.ApprovedAt);
        _ = builder.Property(a => a.JournalEntryId);
        _ = builder.Property(a => a.GlPostedAt);
        _ = builder.Property(a => a.Notes).HasMaxLength(InventoryAdjustment.NotesMaxLength);
        _ = builder.Property(a => a.DecisionReason).HasMaxLength(InventoryAdjustment.DecisionReasonMaxLength);
        _ = builder.Property(a => a.DecisionNotes).HasMaxLength(InventoryAdjustment.NotesMaxLength);
        _ = builder.Property(a => a.DelegatedToUserId);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(a => a.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Warehouse>().WithMany().HasForeignKey(a => a.WarehouseId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(a => new { a.TenantId, a.AdjustmentNumber });
        _ = builder.HasIndex(a => new { a.WarehouseId, a.Status });
    }
}
