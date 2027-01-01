// <copyright file="AbcXyzClassificationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.InventoryOptimization;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.InventoryOptimization;

/// <summary>Mapping of <see cref="AbcXyzClassification"/>.</summary>
public sealed class AbcXyzClassificationConfiguration : IEntityTypeConfiguration<AbcXyzClassification>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AbcXyzClassification> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("inventory_abc_xyz_classifications");
        _ = builder.HasKey(e => e.Id);
        _ = builder.Property(e => e.Id).ValueGeneratedNever();
        _ = builder.Property(e => e.ItemSku).HasMaxLength(100).IsRequired();
        _ = builder.Property(e => e.ItemName).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.AbcClass).HasMaxLength(1).IsRequired();
        _ = builder.Property(e => e.XyzClass).HasMaxLength(1).IsRequired();
        _ = builder.Property(e => e.CombinedQuadrant).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.MetricValue).HasPrecision(18, 4);
        _ = builder.Property(e => e.StockValue).HasPrecision(18, 4);
        _ = builder.HasIndex(e => new { e.TenantId, e.StockItemId, e.WarehouseId, e.PeriodYear, e.PeriodMonth });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
