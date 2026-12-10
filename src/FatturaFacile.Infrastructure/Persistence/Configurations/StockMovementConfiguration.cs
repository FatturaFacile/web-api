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
        _ = builder.Property(m => m.ProductId);
        _ = builder.Property(m => m.WarehouseId);
        _ = builder.Property(m => m.Type).HasMaxLength(StockMovement.TypeMaxLength).IsRequired();
        _ = builder.Property(m => m.Quantity).HasPrecision(18, 4);
        _ = builder.Property(m => m.UnitCost).HasPrecision(18, 4);
        _ = builder.Property(m => m.ReferenceType).HasMaxLength(StockMovement.ReferenceTypeMaxLength);
        _ = builder.Property(m => m.ReferenceId);
        _ = builder.Property(m => m.Notes);
        _ = builder.Property(m => m.StockItemId);
        _ = builder.Property(m => m.SourceLocationId);
        _ = builder.Property(m => m.DestinationLocationId);
        _ = builder.Property(m => m.LotId);
        _ = builder.Property(m => m.Uom).HasMaxLength(20);
        _ = builder.Property(m => m.TotalValuation).HasPrecision(18, 4);
        _ = builder.Property(m => m.MovementType).HasMaxLength(StockMovement.MovementTypeMaxLength);
        _ = builder.Property(m => m.OriginDocumentType).HasMaxLength(StockMovement.ReferenceTypeMaxLength);
        _ = builder.Property(m => m.OriginDocumentId);
        _ = builder.Property(m => m.ExecutedByUserId);
        _ = builder.Property(m => m.ExecutedAt);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(m => m.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<CatalogProduct>().WithMany().HasForeignKey(m => m.ProductId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasOne<Warehouse>().WithMany().HasForeignKey(m => m.WarehouseId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<StockItem>().WithMany().HasForeignKey(m => m.StockItemId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasOne<WarehouseBin>().WithMany().HasForeignKey(m => m.SourceLocationId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasOne<WarehouseBin>().WithMany().HasForeignKey(m => m.DestinationLocationId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasOne<StockLot>().WithMany().HasForeignKey(m => m.LotId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(m => m.ProductId);
        _ = builder.HasIndex(m => m.StockItemId);
        _ = builder.HasIndex(m => new { m.ReferenceType, m.ReferenceId });
        _ = builder.HasIndex(m => new { m.OriginDocumentType, m.OriginDocumentId });
    }
}
