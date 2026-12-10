// <copyright file="StockMovementConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="StockMovement"/> to "stock_movements".
/// </summary>
public sealed class StockMovementConfiguration : IEntityTypeConfiguration<StockMovement>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<StockMovement> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("stock_movements");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Ignore(m => m.SignedQuantity);
        _ = builder.Property(m => m.TenantId);
        _ = builder.Property(m => m.ProductId).IsRequired();
        _ = builder.Property(m => m.WarehouseId);
        _ = builder.Property(m => m.Type).HasMaxLength(StockMovement.TypeMaxLength).IsRequired();
        _ = builder.Property(m => m.Quantity).HasPrecision(18, 4);
        _ = builder.Property(m => m.UnitCost).HasPrecision(18, 4);
        _ = builder.Property(m => m.ReferenceType).HasMaxLength(StockMovement.ReferenceTypeMaxLength);
        _ = builder.Property(m => m.ReferenceId);
        _ = builder.Property(m => m.Notes);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(m => m.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<CatalogProduct>().WithMany().HasForeignKey(m => m.ProductId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasOne<Warehouse>().WithMany().HasForeignKey(m => m.WarehouseId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(m => m.ProductId);
        _ = builder.HasIndex(m => new { m.ReferenceType, m.ReferenceId });
    }
}
