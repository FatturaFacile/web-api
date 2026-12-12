// <copyright file="StockQuantConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="StockQuant"/> to "stock_quants".
/// </summary>
public sealed class StockQuantConfiguration : IEntityTypeConfiguration<StockQuant>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<StockQuant> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("stock_quants");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Ignore(q => q.QuantityAvailable);
        _ = builder.Property(q => q.TenantId);
        _ = builder.Property(q => q.CompanyId);
        _ = builder.Property(q => q.LockVersion).IsConcurrencyToken();
        _ = builder.Property(q => q.WarehouseBinId).IsRequired();
        _ = builder.Property(q => q.StockItemId).IsRequired();
        _ = builder.Property(q => q.LotId);
        _ = builder.Property(q => q.QuantityOnHand).HasPrecision(18, 4);
        _ = builder.Property(q => q.QuantityReserved).HasPrecision(18, 4);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(q => q.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<WarehouseBin>().WithMany().HasForeignKey(q => q.WarehouseBinId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasOne<StockItem>().WithMany().HasForeignKey(q => q.StockItemId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<StockLot>().WithMany().HasForeignKey(q => q.LotId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(q => new { q.WarehouseBinId, q.StockItemId, q.LotId });
        _ = builder.HasIndex(q => new { q.TenantId, q.StockItemId });
    }
}
