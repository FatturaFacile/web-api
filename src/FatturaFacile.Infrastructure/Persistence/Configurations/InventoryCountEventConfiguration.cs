// <copyright file="InventoryCountEventConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="InventoryCountEvent"/> to "inventory_count_events".
/// </summary>
public sealed class InventoryCountEventConfiguration : IEntityTypeConfiguration<InventoryCountEvent>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<InventoryCountEvent> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("inventory_count_events");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.InventoryCountSessionId).IsRequired();
        _ = builder.Property(e => e.InventoryCountLineId);
        _ = builder.Property(e => e.Event).HasMaxLength(InventoryCountEvent.EventMaxLength).IsRequired();
        _ = builder.Property(e => e.UserId);
        _ = builder.Property(e => e.Payload);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<InventoryCountSession>().WithMany().HasForeignKey(e => e.InventoryCountSessionId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.InventoryCountSessionId);
    }
}
