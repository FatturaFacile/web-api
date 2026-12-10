// <copyright file="InventoryCountEntryConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="InventoryCountEntry"/> to "inventory_count_entries".
/// </summary>
public sealed class InventoryCountEntryConfiguration : IEntityTypeConfiguration<InventoryCountEntry>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<InventoryCountEntry> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("inventory_count_entries");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.InventoryCountSessionId).IsRequired();
        _ = builder.Property(e => e.InventoryCountLineId).IsRequired();
        _ = builder.Property(e => e.Round);
        _ = builder.Property(e => e.CountedQuantity).HasPrecision(18, 4);
        _ = builder.Property(e => e.CountedBy);
        _ = builder.Property(e => e.CountedAt);
        _ = builder.Property(e => e.ClientEntryId);
        _ = builder.Property(e => e.DeviceId).HasMaxLength(InventoryCountEntry.DeviceMaxLength);
        _ = builder.Property(e => e.Notes).HasMaxLength(InventoryCountEntry.NotesMaxLength);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<InventoryCountSession>().WithMany().HasForeignKey(e => e.InventoryCountSessionId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<InventoryCountLine>().WithMany().HasForeignKey(e => e.InventoryCountLineId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.InventoryCountLineId);
        _ = builder.HasIndex(e => new { e.TenantId, e.ClientEntryId });
    }
}
