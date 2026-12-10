// <copyright file="InventoryAbcOverrideConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="InventoryAbcOverride"/> to "inventory_abc_overrides".
/// </summary>
public sealed class InventoryAbcOverrideConfiguration : IEntityTypeConfiguration<InventoryAbcOverride>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<InventoryAbcOverride> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("inventory_abc_overrides");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(o => o.TenantId);
        _ = builder.Property(o => o.StockItemId).IsRequired();
        _ = builder.Property(o => o.PreviousClass).HasMaxLength(1);
        _ = builder.Property(o => o.NewClass).HasMaxLength(1);
        _ = builder.Property(o => o.Reason).HasMaxLength(InventoryAbcOverride.ReasonMaxLength).IsRequired();
        _ = builder.Property(o => o.SetBy);
        _ = builder.Property(o => o.SetAt);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(o => o.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<StockItem>().WithMany().HasForeignKey(o => o.StockItemId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(o => o.StockItemId);
    }
}
