// <copyright file="SeasonalIndexConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.InventoryOptimization;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.InventoryOptimization;

/// <summary>Mapping of <see cref="SeasonalIndex"/>.</summary>
public sealed class SeasonalIndexConfiguration : IEntityTypeConfiguration<SeasonalIndex>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SeasonalIndex> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("inventory_seasonal_indices");
        _ = builder.HasKey(e => e.Id);
        _ = builder.Property(e => e.Id).ValueGeneratedNever();
        _ = builder.HasIndex(e => new { e.TenantId, e.StockItemId, e.WarehouseId, e.Month });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
