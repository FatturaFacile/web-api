// <copyright file="InventoryCountApprovalConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="InventoryCountApproval"/> to "inventory_count_approvals".
/// </summary>
public sealed class InventoryCountApprovalConfiguration : IEntityTypeConfiguration<InventoryCountApproval>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<InventoryCountApproval> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("inventory_count_approvals");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(a => a.TenantId);
        _ = builder.Property(a => a.InventoryCountSessionId).IsRequired();
        _ = builder.Property(a => a.InventoryAdjustmentId).IsRequired();
        _ = builder.Property(a => a.Level);
        _ = builder.Property(a => a.RequiredRole).HasMaxLength(50).IsRequired();
        _ = builder.Property(a => a.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(a => a.DecidedBy);
        _ = builder.Property(a => a.DecidedAt);
        _ = builder.Property(a => a.Notes).HasMaxLength(InventoryCountApproval.NotesMaxLength);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(a => a.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<InventoryCountSession>().WithMany().HasForeignKey(a => a.InventoryCountSessionId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<InventoryAdjustment>().WithMany().HasForeignKey(a => a.InventoryAdjustmentId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(a => new { a.InventoryAdjustmentId, a.Level });
    }
}
